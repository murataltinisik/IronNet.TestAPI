using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using TestAPI.Business.Features.Roles.Commands.Create;
using TestAPI.Business.Features.Roles.Commands.Delete;
using TestAPI.Business.Features.Roles.Commands.Restore;
using TestAPI.Business.Features.Roles.Commands.Update;
using TestAPI.Business.Features.Roles.Queries.GetLookup;
using TestAPI.Business.Features.Roles.Queries.GetPaginate;

namespace TestAPI.Controllers;

/// <summary>
/// Roles (e.g. SUPER_ADMIN) that group permissions and are assigned to users.
/// </summary>
/// <remarks>
/// Errors use the shared error body (message, errors, errorType, traceId). Every route can also answer
/// 403 when the caller's IP is blacklisted and 500 on an unexpected server error.
/// </remarks>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class RolesController : ControllerBase
{
    private readonly IMediator _mediator;

    public RolesController(IMediator mediator)
        => _mediator = mediator;

    /// <summary>
    /// Returns one page of roles. Cached.
    /// </summary>
    /// <param name="page">Page number, starting at 1.</param>
    /// <param name="size">Items per page, at most 100.</param>
    /// <param name="filter">Optional filter, e.g. <c>createdAt ge '2026-01-01' and key contains 'ADMIN'</c>: eq, ne, gt, ge, lt, le, contains, startswith, endswith, in, and/or/not, parentheses.</param>
    /// <param name="sort">Optional sort fields, "-" for descending, e.g. <c>-createdAt</c>; the default is newest first.</param>
    /// <response code="200">The page: items plus paging information.</response>
    /// <response code="400">Page or size is invalid, the size is above 100, or the filter or sort is invalid.</response>
    /// <response code="401">No valid access token, or the session was ended.</response>
    /// <response code="403">The caller lacks the SUPER_ADMIN role or the Roles.List permission.</response>
    [HttpGet("page/{page}/size/{size}")]
    public async Task<IActionResult> GetPaginate([FromRoute] int page, [FromRoute] int size, [FromQuery] string? filter = null, [FromQuery] string? sort = null, CancellationToken cancellationToken = default)
        => Ok(await _mediator.Send(new GetPaginateRoleQuery { Page = page, Size = size, Filter = filter, Sort = sort }, cancellationToken));

    /// <summary>
    /// Returns every role as a short list for pickers. Cached.
    /// </summary>
    /// <response code="200">The roles.</response>
    /// <response code="401">No valid access token, or the session was ended.</response>
    /// <response code="403">The caller lacks the SUPER_ADMIN role or the Roles.List permission.</response>
    [HttpGet("lookup")]
    public async Task<IActionResult> GetLookup(CancellationToken cancellationToken = default)
        => Ok(await _mediator.Send(new GetLookupRoleQuery(), cancellationToken));

    /// <summary>
    /// Creates a role.
    /// </summary>
    /// <response code="200">The role was created; the body holds it.</response>
    /// <response code="400">Validation failed or a role with the same key exists.</response>
    /// <response code="401">No valid access token, or the session was ended.</response>
    /// <response code="403">The caller lacks the SUPER_ADMIN / USER_MANAGER role or the Roles.Create permission.</response>
    /// <response code="429">Too many requests from this client; retry after the period in the message.</response>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateRoleCommand command, CancellationToken cancellationToken = default)
        => Ok(await _mediator.Send(command, cancellationToken));

    /// <summary>
    /// Updates a role. The previous and new values are written to the audit log.
    /// </summary>
    /// <param name="id">The role's identifier.</param>
    /// <response code="202">The role was updated; the body holds it.</response>
    /// <response code="400">Validation failed, the role does not exist, or another one has the same key.</response>
    /// <response code="401">No valid access token, or the session was ended.</response>
    /// <response code="403">The caller lacks the SUPER_ADMIN / USER_MANAGER role or the Roles.Update permission.</response>
    /// <response code="429">Too many requests from this client; retry after the period in the message.</response>
    [HttpPut("{id}")]
    public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateRoleCommand command, CancellationToken cancellationToken = default)
    {
        command.Id = id;
        return Accepted(await _mediator.Send(command, cancellationToken));
    }

    /// <summary>
    /// Deletes a role (soft delete; it can be restored).
    /// </summary>
    /// <param name="id">The role's identifier.</param>
    /// <response code="204">The role was deleted.</response>
    /// <response code="400">The role does not exist.</response>
    /// <response code="401">No valid access token, or the session was ended.</response>
    /// <response code="403">The caller lacks the SUPER_ADMIN role or the Roles.Delete permission.</response>
    /// <response code="429">Too many requests from this client; retry after the period in the message.</response>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete([FromRoute] Guid id, CancellationToken cancellationToken = default)
    {
        await _mediator.Send(new DeleteRoleCommand { Id = id }, cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Restores a deleted role.
    /// </summary>
    /// <param name="id">The role's identifier.</param>
    /// <response code="202">The role was restored; the body holds it.</response>
    /// <response code="400">The role does not exist or is not deleted.</response>
    /// <response code="401">No valid access token, or the session was ended.</response>
    /// <response code="403">The caller lacks the SUPER_ADMIN role or the Roles.Restore permission.</response>
    /// <response code="429">Too many requests from this client; retry after the period in the message.</response>
    [HttpPatch("{id}/restore")]
    public async Task<IActionResult> Restore([FromRoute] Guid id, CancellationToken cancellationToken = default)
        => Accepted(await _mediator.Send(new RestoreRoleCommand { Id = id }, cancellationToken));
}
