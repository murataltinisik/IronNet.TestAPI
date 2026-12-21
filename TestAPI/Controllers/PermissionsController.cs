using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using TestAPI.Business.Features.Permissions.Commands.Create;
using TestAPI.Business.Features.Permissions.Commands.Delete;
using TestAPI.Business.Features.Permissions.Commands.Restore;
using TestAPI.Business.Features.Permissions.Commands.Update;
using TestAPI.Business.Features.Permissions.Queries.GetLookup;
using TestAPI.Business.Features.Permissions.Queries.GetPaginate;

namespace TestAPI.Controllers;

/// <summary>
/// Permissions (e.g. "Users.Create") that roles and users are granted; they guard every protected route.
/// </summary>
/// <remarks>
/// Errors use the shared error body (message, errors, errorType, traceId). Every route can also answer
/// 403 when the caller's IP is blacklisted and 500 on an unexpected server error.
/// </remarks>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class PermissionsController : ControllerBase
{
    private readonly IMediator _mediator;

    public PermissionsController(IMediator mediator)
        => _mediator = mediator;

    /// <summary>
    /// Returns one page of permissions. Cached.
    /// </summary>
    /// <param name="page">Page number, starting at 1.</param>
    /// <param name="size">Items per page, at most 100.</param>
    /// <param name="filter">Optional filter, e.g. <c>createdAt ge '2026-01-01' and key startswith 'Users.'</c>: eq, ne, gt, ge, lt, le, contains, startswith, endswith, in, and/or/not, parentheses.</param>
    /// <param name="sort">Optional sort fields, "-" for descending, e.g. <c>-createdAt</c>; the default is newest first.</param>
    /// <response code="200">The page: items plus paging information.</response>
    /// <response code="400">Page or size is invalid, the size is above 100, or the filter or sort is invalid.</response>
    /// <response code="401">No valid access token, or the session was ended.</response>
    /// <response code="403">The caller lacks the SUPER_ADMIN role or the Permissions.List permission.</response>
    [HttpGet("page/{page}/size/{size}")]
    public async Task<IActionResult> GetPaginate([FromRoute] int page, [FromRoute] int size, [FromQuery] string? filter = null, [FromQuery] string? sort = null, CancellationToken cancellationToken = default)
        => Ok(await _mediator.Send(new GetPaginatePermissionQuery { Page = page, Size = size, Filter = filter, Sort = sort }, cancellationToken));

    /// <summary>
    /// Returns every permission as a short list for pickers. Cached.
    /// </summary>
    /// <response code="200">The permissions.</response>
    /// <response code="401">No valid access token, or the session was ended.</response>
    /// <response code="403">The caller lacks the SUPER_ADMIN role or the Permissions.List permission.</response>
    [HttpGet("lookup")]
    public async Task<IActionResult> GetLookup(CancellationToken cancellationToken = default)
        => Ok(await _mediator.Send(new GetLookupPermissionQuery(), cancellationToken));

    /// <summary>
    /// Creates a permission.
    /// </summary>
    /// <response code="200">The permission was created; the body holds it.</response>
    /// <response code="400">Validation failed or a permission with the same key exists.</response>
    /// <response code="401">No valid access token, or the session was ended.</response>
    /// <response code="403">The caller lacks the SUPER_ADMIN / USER_MANAGER role or the Permissions.Create permission.</response>
    /// <response code="429">Too many requests from this client; retry after the period in the message.</response>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreatePermissionCommand command, CancellationToken cancellationToken = default)
        => Ok(await _mediator.Send(command, cancellationToken));

    /// <summary>
    /// Updates a permission. The previous and new values are written to the audit log.
    /// </summary>
    /// <param name="id">The permission's identifier.</param>
    /// <response code="202">The permission was updated; the body holds it.</response>
    /// <response code="400">Validation failed, the permission does not exist, or another one has the same key.</response>
    /// <response code="401">No valid access token, or the session was ended.</response>
    /// <response code="403">The caller lacks the SUPER_ADMIN / USER_MANAGER role or the Permissions.Update permission.</response>
    /// <response code="429">Too many requests from this client; retry after the period in the message.</response>
    [HttpPut("{id}")]
    public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdatePermissionCommand command, CancellationToken cancellationToken = default)
    {
        command.Id = id;
        return Accepted(await _mediator.Send(command, cancellationToken));
    }

    /// <summary>
    /// Deletes a permission (soft delete; it can be restored).
    /// </summary>
    /// <param name="id">The permission's identifier.</param>
    /// <response code="204">The permission was deleted.</response>
    /// <response code="400">The permission does not exist.</response>
    /// <response code="401">No valid access token, or the session was ended.</response>
    /// <response code="403">The caller lacks the SUPER_ADMIN role or the Permissions.Delete permission.</response>
    /// <response code="429">Too many requests from this client; retry after the period in the message.</response>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete([FromRoute] Guid id, CancellationToken cancellationToken = default)
    {
        await _mediator.Send(new DeletePermissionCommand { Id = id }, cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Restores a deleted permission.
    /// </summary>
    /// <param name="id">The permission's identifier.</param>
    /// <response code="202">The permission was restored; the body holds it.</response>
    /// <response code="400">The permission does not exist or is not deleted.</response>
    /// <response code="401">No valid access token, or the session was ended.</response>
    /// <response code="403">The caller lacks the SUPER_ADMIN role or the Permissions.Restore permission.</response>
    /// <response code="429">Too many requests from this client; retry after the period in the message.</response>
    [HttpPatch("{id}/restore")]
    public async Task<IActionResult> Restore([FromRoute] Guid id, CancellationToken cancellationToken = default)
        => Accepted(await _mediator.Send(new RestorePermissionCommand { Id = id }, cancellationToken));
}
