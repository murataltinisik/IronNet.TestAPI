using TestAPI.Entity;
using TestAPI.Entity.Enums;

namespace TestAPI.Business.DataAccess.Services.Abstractions;

public interface ILoginHistoryService
{
    /// <summary>
    /// Records a login attempt in an isolated DI scope so the entry is persisted
    /// regardless of whether the main request transaction rolls back.
    /// </summary>
    /// <remarks>
    /// Use this for failed login attempts or any audit entry that must survive
    /// a rollback. The referenced user (if any) must already be committed to the
    /// database; otherwise the insert will fail with a foreign key violation,
    /// since the isolated scope cannot see uncommitted rows from the main transaction.
    /// Pass <c>null</c> for <paramref name="userId"/> when the user does not exist.
    /// </remarks>
    /// <param name="userId">The user's Id, or <c>null</c> if no matching user was found.</param>
    /// <param name="identifier">The email or username used for the attempt.</param>
    /// <param name="status">The outcome of the login attempt.</param>
    /// <returns>The persisted login history entry.</returns>
    Task<LoginHistory> SaveAsync(Guid? userId, string identifier, LoginStatusType status);

    /// <summary>
    /// Adds a login history entry to the current request's DbContext without
    /// calling <c>SaveChanges</c>. The entry is committed together with the
    /// main transaction and rolled back if the request fails.
    /// </summary>
    /// <remarks>
    /// Use this when the referenced user is created within the same request
    /// (e.g. registration). Because both entities share the same context,
    /// EF Core orders the inserts so the user row is written before the
    /// login history row, satisfying the foreign key constraint.
    /// The Id is generated client-side, so it can be used immediately
    /// (e.g. for caching) before the transaction is committed.
    /// </remarks>
    /// <param name="userId">The Id of the user the entry belongs to.</param>
    /// <param name="identifier">The email or username used for the attempt.</param>
    /// <param name="status">The outcome of the login attempt.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The tracked (not yet persisted) login history entry.</returns>
    Task<LoginHistory> AddAsync(Guid userId, string identifier, LoginStatusType status, CancellationToken cancellationToken = default);
}