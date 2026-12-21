using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using TestAPI.Business.Features.BlackListIps.Commands.Create;
using TestAPI.Business.Features.BlackListIps.Commands.Delete;
using TestAPI.Business.Features.BlackListIps.Commands.Restore;
using TestAPI.Business.Features.BlackListIps.Queries.GetPaginate;

namespace TestAPI.Controllers;

/// <summary>
/// Blocked IP addresses: requests from a listed address are refused (403) before they reach any controller.
/// </summary>
/// <remarks>
/// Errors use the shared error body (message, errors, errorType, traceId). Every route can also answer
/// 403 when the caller's IP is blacklisted and 500 on an unexpected server error.
/// </remarks>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class BlackListIpsController : ControllerBase
{
    private readonly IMediator _mediator;

    public BlackListIpsController(IMediator mediator)
        => _mediator = mediator;

    /// <summary>
    /// Returns one page of blocked IP addresses. Cached.
    /// </summary>
    /// <param name="page">Page number, starting at 1.</param>
    /// <param name="size">Items per page, at most 100.</param>
    /// <param name="filter">Optional filter, e.g. <c>createdAt ge '2026-01-01' and isAutomatic eq false</c>: eq, ne, gt, ge, lt, le, contains, startswith, endswith, in, and/or/not, parentheses.</param>
    /// <param name="sort">Optional sort fields, "-" for descending, e.g. <c>-createdAt</c>; the default is newest first.</param>
    /// <response code="200">The page: items plus paging information.</response>
    /// <response code="400">Page or size is invalid, the size is above 100, or the filter or sort is invalid.</response>
    /// <response code="401">No valid access token, or the session was ended.</response>
    /// <response code="403">The caller lacks the SUPER_ADMIN / SYSTEM_MANAGER role or the BlackListIps.List permission.</response>
    [HttpGet("page/{page}/size/{size}")]
    public async Task<IActionResult> GetPaginate([FromRoute] int page, [FromRoute] int size, [FromQuery] string? filter = null, [FromQuery] string? sort = null, CancellationToken cancellationToken = default)
        => Ok(await _mediator.Send(new GetPaginateBlackListIpQuery { Page = page, Size = size, Filter = filter, Sort = sort }, cancellationToken));

    /// <summary>
    /// Blocks an IP address from now on.
    /// </summary>
    /// <response code="200">The address was added; the body holds the new entry.</response>
    /// <response code="400">Validation failed (not a valid IP address) or the address is already blocked.</response>
    /// <response code="401">No valid access token, or the session was ended.</response>
    /// <response code="403">The caller lacks the SUPER_ADMIN / SYSTEM_MANAGER role or the BlackListIps.Create permission.</response>
    /// <response code="429">Too many requests from this client; retry after the period in the message.</response>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateBlackListIpCommand command, CancellationToken cancellationToken = default)
        => Ok(await _mediator.Send(command, cancellationToken));

    /// <summary>
    /// Removes an IP address from the block list (soft delete; it can be restored).
    /// </summary>
    /// <param name="id">The entry's identifier.</param>
    /// <response code="204">The address is no longer blocked.</response>
    /// <response code="400">The entry does not exist.</response>
    /// <response code="401">No valid access token, or the session was ended.</response>
    /// <response code="403">The caller lacks the SUPER_ADMIN / SYSTEM_MANAGER role or the BlackListIps.Delete permission.</response>
    /// <response code="429">Too many requests from this client; retry after the period in the message.</response>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete([FromRoute] Guid id, CancellationToken cancellationToken = default)
    {
        await _mediator.Send(new DeleteBlackListIpCommand { Id = id }, cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Puts a removed entry back on the block list.
    /// </summary>
    /// <param name="id">The entry's identifier.</param>
    /// <response code="202">The address is blocked again; the body holds the entry.</response>
    /// <response code="400">The entry does not exist or is not deleted.</response>
    /// <response code="401">No valid access token, or the session was ended.</response>
    /// <response code="403">The caller lacks the SUPER_ADMIN / SYSTEM_MANAGER role or the BlackListIps.Restore permission.</response>
    /// <response code="429">Too many requests from this client; retry after the period in the message.</response>
    [HttpPatch("{id}/restore")]
    public async Task<IActionResult> Restore([FromRoute] Guid id, CancellationToken cancellationToken = default)
        => Accepted(await _mediator.Send(new RestoreBlackListIpCommand { Id = id }, cancellationToken));
}
