using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Business.DataAccess.Services.Abstractions;
using TestAPI.Entity;

namespace TestAPI.Business.DataAccess.Services.Implementations;

public class ClaimsBuilderService : IClaimsBuilderService
{
    private readonly IUserRoleRepository _userRoleRepository;
    private readonly IUserSettingRepository _userSettingRepository;
    private readonly IUserMetaDataRepository _userMetaDataRepository;
    private readonly IUserPermissionRepository _userPermissionRepository;

    public ClaimsBuilderService(
        IUserRoleRepository userRoleRepository,
        IUserSettingRepository userSettingRepository,
        IUserMetaDataRepository userMetaDataRepository,
        IUserPermissionRepository userPermissionRepository)
    {
        _userRoleRepository = userRoleRepository;
        _userSettingRepository = userSettingRepository;
        _userMetaDataRepository = userMetaDataRepository;
        _userPermissionRepository = userPermissionRepository;
    }

    public async Task<IList<Claim>> BuildAsync(User user, string refreshTokenFamilyId, CancellationToken cancellationToken = default)
    {
        // Fetch role keys assigned to this user.
        IList<string> roles = (await _userRoleRepository.GetAllAsync(
                predicate: x => x.UserId == user.Id,
                include: x => x.Include(ur => ur.Role),
                cancellationToken: cancellationToken))
            .Select(x => x.Role.Key)
            .ToList();

        // Fetch permission keys assigned to this user.
        IList<string> permissions = (await _userPermissionRepository.GetAllAsync(
                predicate: x => x.UserId == user.Id,
                include: x => x.Include(up => up.Permission),
                cancellationToken: cancellationToken))
            .Select(x => x.Permission.Key)
            .ToList();

        // Fetch user settings (e.g. theme, language, layout).
        IEnumerable<UserSetting> userSettings = await _userSettingRepository.GetAllAsync(
            predicate: x => x.UserId == user.Id,
            cancellationToken: cancellationToken);

        // Fetch user metadata entries with their key definitions.
        IEnumerable<UserMetaData> userMetaDatas = await _userMetaDataRepository.GetAllAsync(
            predicate: x => x.UserId == user.Id,
            include: x => x.Include(m => m.MetaDataKey),
            cancellationToken: cancellationToken);

        // Start with the identity claims every token must carry.
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.Username),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.GivenName, user.Name),
            new(ClaimTypes.Surname, user.Surname),
            new("EmailConfirmed", user.IsEmailConfirmed.ToString()),
            new("TwoFactorEnabled", user.IsTwoFactorEnabled.ToString()),
            new("fid", refreshTokenFamilyId),
        };

        // Each role gets its own claim so [Authorize(Roles = "...")] works out of the box.
        foreach (string role in roles)
            claims.Add(new(ClaimTypes.Role, role));

        // Custom "permission" claim for endpoint-level access checks.
        foreach (string permission in permissions)
            claims.Add(new("permission", permission));

        // Each setting gets its own claim keyed by the enum name (e.g. "setting_theme", "setting_language").
        foreach (UserSetting setting in userSettings)
            claims.Add(new($"setting_{setting.Key.ToString().ToLowerInvariant()}", setting.Value));

        // Each metadata entry gets its own claim keyed by the metadata key string (e.g. "meta_bio", "meta_website").
        foreach (UserMetaData meta in userMetaDatas)
            claims.Add(new($"meta_{meta.MetaDataKey.Key.ToLowerInvariant()}", meta.Value));

        return claims;
    }
}