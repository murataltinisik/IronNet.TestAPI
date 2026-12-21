using IronNet.Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using TestAPI.Entity;
using TestAPI.Infrastructure.Persistence;

namespace TestAPI.Infrastructure.Seed;

/// <summary>
/// Creates the first administrator from the <c>Seed:Admin</c> settings (<c>Seed__Admin__*</c> in
/// .env): the SUPER_ADMIN role and every permission, with a confirmed e-mail address.
/// </summary>
/// <remarks>
/// <para>
/// Not part of the migration like the roles and permissions: the password is hashed with Argon2
/// and a random salt, so a <c>HasData</c> row would differ on every build, and the password would
/// end up in the migration file in the repository.
/// </para>
/// <para>
/// Runs at start-up and after the first migration (<c>dotnet run -- --seed</c>). It only adds the
/// user when no user has that e-mail address or user name, so a password changed later is kept;
/// to stop it, leave <c>Seed__Admin__Password</c> empty.
/// </para>
/// </remarks>
public static class AdminSeeder
{
    public static async Task<string> SeedAsync(IServiceProvider services, CancellationToken cancellationToken = default)
    {
        using IServiceScope scope = services.CreateScope();
        IConfiguration config = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        IConfigurationSection admin = config.GetSection("Seed:Admin");
        string email = admin["Email"]?.Trim() ?? string.Empty;
        string username = admin["Username"]?.Trim() ?? string.Empty;
        string password = admin["Password"] ?? string.Empty;
        if (email.Length == 0 || username.Length == 0 || password.Length == 0)
            return "Seed:Admin is not set; no administrator was created.";

        ApplicationDbContext db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        // Deleted users count too: their e-mail and user name are still taken by the unique indexes.
        bool exists = await db.Users.IgnoreQueryFilters().AnyAsync(u => u.Email == email || u.Username == username, cancellationToken);
        if (exists)
            return $"The administrator {username} already exists.";

        Role? superAdmin = await db.Roles.FirstOrDefaultAsync(r => r.Key == AuthorizationSeed.SuperAdmin, cancellationToken);
        if (superAdmin is null)
            return $"The {AuthorizationSeed.SuperAdmin} role is missing: run the migrations first.";

        IHashService hash = scope.ServiceProvider.GetRequiredService<IHashService>();
        DateTime now = DateTime.UtcNow;
        var user = new User
        {
            Id = Guid.NewGuid(),
            Name = admin["Name"]?.Trim() is { Length: > 0 } name ? name : "Admin",
            Surname = admin["Surname"]?.Trim() is { Length: > 0 } surname ? surname : "User",
            Username = username,
            Email = email,
            Password = hash.Hash(password),
            IsEmailConfirmed = true,
            IsActive = true,
            CreatedAt = now,
            UpdatedAt = now
        };
        db.Users.Add(user);
        db.UserRoles.Add(new UserRole { Id = Guid.NewGuid(), UserId = user.Id, RoleId = superAdmin.Id, CreatedAt = now, UpdatedAt = now });

        // The API checks the role and the permission of a route, so the administrator needs both.
        List<Guid> permissionIds = await db.Permissions.Select(p => p.Id).ToListAsync(cancellationToken);
        db.UserPermissions.AddRange(permissionIds.Select(id => new UserPermission { Id = Guid.NewGuid(), UserId = user.Id, PermissionId = id, CreatedAt = now, UpdatedAt = now }));

        await db.SaveChangesAsync(cancellationToken);
        // A user list cached in Redis before (it outlives the API) would not show the new user.
        // The user is saved either way: Redis being down must not fail the seed.
        try
        {
            await scope.ServiceProvider.GetRequiredService<ICacheService>().RemoveByPrefixAsync("Users", cancellationToken);
        }
        catch
        {
            // Expires on its own after 30 minutes.
        }
        return $"Administrator {username} <{email}> created with {AuthorizationSeed.SuperAdmin} and {permissionIds.Count} permissions.";
    }

    /// <summary>
    /// Start-up: seeds and logs the result. A database that is not migrated yet, or not reachable,
    /// only logs a warning: the API still starts.
    /// </summary>
    public static async Task TrySeedAsync(IServiceProvider services, ILogger logger)
    {
        try
        {
            logger.LogInformation("{Result}", await SeedAsync(services));
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "The administrator could not be seeded.");
        }
    }
}
