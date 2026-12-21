using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using TestAPI.Business.Features.Users.Commands.ConfirmEmailChange;
using TestAPI.Business.Features.Users.Commands.Create;
using TestAPI.Business.Features.Users.Commands.Delete;
using TestAPI.Business.Features.Users.Commands.ErasePersonalData;
using TestAPI.Business.Features.Users.Commands.Restore;
using TestAPI.Business.Features.Users.Commands.SendEmailChange;
using TestAPI.Business.Features.Users.Commands.SendEmailVerification;
using TestAPI.Business.Features.Users.Commands.Update;
using TestAPI.Business.Features.Users.Commands.UpdatePassword;
using TestAPI.Business.Features.Users.Commands.VerifyEmail;
using TestAPI.Business.Features.Users.Queries.GetLookup;
using TestAPI.Business.Features.Users.Queries.ExportMyPersonalData;
using TestAPI.Business.Features.Users.Queries.ExportPersonalData;
using TestAPI.Business.Features.Users.Queries.GetPaginate;

namespace TestAPI.Controllers;

/// <summary>
/// User accounts: administration (list, create, update, delete, restore, password reset) and the
/// signed-in user's own e-mail verification and e-mail change flows.
/// </summary>
/// <remarks>
/// Errors use the shared error body (message, errors, errorType, traceId). Every route can also answer
/// 403 when the caller's IP is blacklisted and 500 on an unexpected server error.
/// </remarks>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IMediator _mediator;

    public UsersController(IMediator mediator)
        => _mediator = mediator;

    /// <summary>
    /// Returns one page of users (soft-deleted ones excluded). Results are cached for 30 seconds.
    /// </summary>
    /// <param name="page">Page number, starting at 1.</param>
    /// <param name="size">Items per page, at most 100.</param>
    /// <param name="filter">Optional filter, e.g. <c>createdAt ge '2026-01-01' and isActive eq true and email endswith '@example.com'</c>: eq, ne, gt, ge, lt, le, contains, startswith, endswith, in, and/or/not, parentheses.</param>
    /// <param name="sort">Optional sort fields, "-" for descending, e.g. <c>-createdAt</c>; the default is newest first.</param>
    /// <response code="200">The page: items plus paging information (total count, pages).</response>
    /// <response code="400">Page or size is invalid, the size is above 100, or the filter or sort is invalid.</response>
    /// <response code="401">No valid access token, or the session was ended.</response>
    /// <response code="403">The caller lacks the SUPER_ADMIN / SYSTEM_MANAGER role or the Users.List permission.</response>
    [HttpGet("page/{page}/size/{size}")]
    public async Task<IActionResult> GetPaginate([FromRoute] int page, [FromRoute] int size, [FromQuery] string? filter = null, [FromQuery] string? sort = null, CancellationToken cancellationToken = default)
        => Ok(await _mediator.Send(new GetPaginateUserQuery { Page = page, Size = size, Filter = filter, Sort = sort }, cancellationToken));

    /// <summary>
    /// Returns every active user as a short list (id, full name, e-mail) for drop-downs and pickers. Cached for 30 seconds.
    /// </summary>
    /// <response code="200">The active users (id, full name, e-mail).</response>
    /// <response code="401">No valid access token, or the session was ended.</response>
    /// <response code="403">The caller lacks the SUPER_ADMIN / SYSTEM_MANAGER role or the Users.List permission.</response>
    [HttpGet("lookup")]
    public async Task<IActionResult> GetLookup(CancellationToken cancellationToken = default)
        => Ok(await _mediator.Send(new GetLookupUserQuery(), cancellationToken));

    /// <summary>
    /// Creates a user account. The password is hashed before it is stored; the action is audit-logged
    /// and the users cache is cleared.
    /// </summary>
    /// <response code="200">The user was created; the body holds the new user's details.</response>
    /// <response code="400">Validation failed (name, e-mail, username, password rules), or the e-mail or username is already taken.</response>
    /// <response code="401">No valid access token, or the session was ended.</response>
    /// <response code="403">The caller lacks the SUPER_ADMIN / SYSTEM_MANAGER role or the Users.Create permission.</response>
    /// <response code="429">Too many requests from this client; retry after the period in the message.</response>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateUserCommand command, CancellationToken cancellationToken = default)
        => Ok(await _mediator.Send(command, cancellationToken));

    /// <summary>
    /// Updates a user's first name, last name and username. The previous and new values are written to the audit log.
    /// </summary>
    /// <param name="id">The user's identifier.</param>
    /// <response code="202">The update was applied; the body holds the updated user.</response>
    /// <response code="400">Validation failed, the user does not exist, or the username is already taken.</response>
    /// <response code="401">No valid access token, or the session was ended.</response>
    /// <response code="403">The caller lacks the SUPER_ADMIN / SYSTEM_MANAGER role or the Users.Update permission.</response>
    /// <response code="429">Too many requests from this client; retry after the period in the message.</response>
    [HttpPut("{id}")]
    public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateUserCommand command, CancellationToken cancellationToken = default)
    {
        command.Id = id;
        return Accepted(await _mediator.Send(command, cancellationToken));
    }

    /// <summary>
    /// Soft-deletes a user: the account is hidden and can no longer sign in, but can be restored.
    /// </summary>
    /// <param name="id">The user's identifier.</param>
    /// <response code="204">The user was deleted.</response>
    /// <response code="400">The identifier is invalid or the user does not exist.</response>
    /// <response code="401">No valid access token, or the session was ended.</response>
    /// <response code="403">The caller lacks the SUPER_ADMIN role or the Users.Delete permission.</response>
    /// <response code="429">Too many requests from this client; retry after the period in the message.</response>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete([FromRoute] Guid id, CancellationToken cancellationToken = default)
    {
        await _mediator.Send(new DeleteUserCommand { Id = id }, cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Restores a soft-deleted user, so the account can sign in again.
    /// </summary>
    /// <param name="id">The user's identifier.</param>
    /// <response code="202">The user was restored; the body holds the restored user.</response>
    /// <response code="400">The identifier is invalid, the user does not exist, or the user is not deleted.</response>
    /// <response code="401">No valid access token, or the session was ended.</response>
    /// <response code="403">The caller lacks the SUPER_ADMIN role or the Users.Restore permission.</response>
    /// <response code="429">Too many requests from this client; retry after the period in the message.</response>
    [HttpPatch("{id}/restore")]
    public async Task<IActionResult> Restore([FromRoute] Guid id, CancellationToken cancellationToken = default)
        => Accepted(await _mediator.Send(new RestoreUserCommand { Id = id }, cancellationToken));

    /// <summary>
    /// Exports everything stored about a user (KVKK/GDPR right of access): the account, login history,
    /// logs, audit entries, settings and metadata, grouped by entity. Deleted accounts are included.
    /// </summary>
    /// <param name="id">The user's identifier.</param>
    /// <response code="200">The export: the user's id, when it was made and the rows per entity.</response>
    /// <response code="400">The user does not exist.</response>
    /// <response code="401">No valid access token, or the session was ended.</response>
    /// <response code="403">The caller lacks the SUPER_ADMIN role or the Users.ExportPersonalData permission.</response>
    [HttpGet("{id}/personal-data")]
    public async Task<IActionResult> ExportPersonalData([FromRoute] Guid id, CancellationToken cancellationToken = default)
        => Ok(await _mediator.Send(new ExportPersonalDataQuery { Id = id }, cancellationToken));

    /// <summary>
    /// Erases a user's personal data (KVKK/GDPR right to erasure). Names, e-mail, username, IP addresses
    /// and user agents are anonymized everywhere, verification codes are deleted, the account is deleted
    /// and locked, and its session ends. This cannot be undone.
    /// </summary>
    /// <param name="id">The user's identifier.</param>
    /// <response code="200">The data was erased; the body lists the anonymized and deleted rows per entity.</response>
    /// <response code="400">The user does not exist.</response>
    /// <response code="401">No valid access token, or the session was ended.</response>
    /// <response code="403">The caller lacks the SUPER_ADMIN role or the Users.ErasePersonalData permission.</response>
    /// <response code="429">Too many requests from this client; retry after the period in the message.</response>
    [HttpPost("{id}/personal-data/erase")]
    public async Task<IActionResult> ErasePersonalData([FromRoute] Guid id, CancellationToken cancellationToken = default)
        => Ok(await _mediator.Send(new ErasePersonalDataCommand { Id = id }, cancellationToken));

    /// <summary>
    /// Exports everything stored about the signed-in user (KVKK/GDPR right of access).
    /// </summary>
    /// <response code="200">The export: the user's id, when it was made and the rows per entity.</response>
    /// <response code="401">No valid access token, or the session was ended.</response>
    [HttpGet("me/personal-data")]
    public async Task<IActionResult> ExportMyPersonalData(CancellationToken cancellationToken = default)
        => Ok(await _mediator.Send(new ExportMyPersonalDataQuery(), cancellationToken));

    /// <summary>
    /// Sets a new password for a user (administrator reset). The password must be sent twice and is hashed before it is stored.
    /// </summary>
    /// <param name="id">The user's identifier.</param>
    /// <response code="202">The password was changed.</response>
    /// <response code="400">Validation failed (password rules, the two passwords differ) or the user does not exist.</response>
    /// <response code="401">No valid access token, or the session was ended.</response>
    /// <response code="403">The caller lacks the SUPER_ADMIN role or the Users.UpdatePassword permission.</response>
    /// <response code="429">Too many requests from this client; retry after the period in the message.</response>
    [HttpPatch("{id}/password")]
    public async Task<IActionResult> UpdatePassword([FromRoute] Guid id, [FromBody] UpdatePasswordUserCommand command, CancellationToken cancellationToken = default)
    {
        command.Id = id;
        return Accepted(await _mediator.Send(command, cancellationToken));
    }

    /// <summary>
    /// Sends a verification code to the signed-in user's e-mail address.
    /// </summary>
    /// <response code="200">The code was sent.</response>
    /// <response code="400">The account is inactive or locked.</response>
    /// <response code="401">No valid access token, or the session was ended.</response>
    /// <response code="429">Too many requests from this client; retry after the period in the message.</response>
    [HttpPost("me/email/verification")]
    public async Task<IActionResult> SendEmailVerification(CancellationToken cancellationToken = default)
        => Ok(await _mediator.Send(new SendEmailVerificationCommand(), cancellationToken));

    /// <summary>
    /// Confirms the signed-in user's e-mail address with the code sent by <c>me/email/verification</c>.
    /// </summary>
    /// <response code="200">The e-mail address is verified.</response>
    /// <response code="400">The code is missing, wrong or expired, or the account is inactive or locked.</response>
    /// <response code="401">No valid access token, or the session was ended.</response>
    /// <response code="429">Too many requests from this client; retry after the period in the message.</response>
    [HttpPost("me/email/verify")]
    public async Task<IActionResult> VerifyEmail([FromBody] VerifyEmailCommand command, CancellationToken cancellationToken = default)
        => Ok(await _mediator.Send(command, cancellationToken));

    /// <summary>
    /// Starts an e-mail change for the signed-in user: a code is sent to the new address.
    /// </summary>
    /// <response code="200">The code was sent to the new address.</response>
    /// <response code="400">The new address is invalid or already used by another account, or the account is inactive or locked.</response>
    /// <response code="401">No valid access token, or the session was ended.</response>
    /// <response code="429">Too many requests from this client; retry after the period in the message.</response>
    [HttpPost("me/email/change")]
    public async Task<IActionResult> SendEmailChange([FromBody] SendEmailChangeCommand command, CancellationToken cancellationToken = default)
        => Ok(await _mediator.Send(command, cancellationToken));

    /// <summary>
    /// Completes an e-mail change with the code sent to the new address; the new address replaces the old one.
    /// </summary>
    /// <response code="202">The e-mail address was changed.</response>
    /// <response code="400">The code is wrong or expired, the new address is already taken, or the account is inactive or locked.</response>
    /// <response code="401">No valid access token, or the session was ended.</response>
    /// <response code="429">Too many requests from this client; retry after the period in the message.</response>
    [HttpPatch("me/email")]
    public async Task<IActionResult> ConfirmEmailChange([FromBody] ConfirmEmailChangeCommand command, CancellationToken cancellationToken = default)
        => Accepted(await _mediator.Send(command, cancellationToken));
}
