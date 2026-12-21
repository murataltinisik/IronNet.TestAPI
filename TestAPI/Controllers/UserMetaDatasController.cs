using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using TestAPI.Business.Features.UserMetaDatas.Commands.Create;
using TestAPI.Business.Features.UserMetaDatas.Commands.Delete;
using TestAPI.Business.Features.UserMetaDatas.Queries.GetPaginateByUser;

namespace TestAPI.Controllers;

/// <summary>
/// Metadata values of users (a value for a metadata key, e.g. Department = "Sales").
/// </summary>
/// <remarks>
/// Errors use the shared error body (message, errors, errorType, traceId). Every route can also answer
/// 403 when the caller's IP is blacklisted and 500 on an unexpected server error.
/// </remarks>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class UserMetaDatasController : ControllerBase
{
    private readonly IMediator _mediator;

    public UserMetaDatasController(IMediator mediator)
        => _mediator = mediator;

    /// <summary>
    /// Returns one page of a user's metadata values. Cached.
    /// </summary>
    /// <param name="userId">The user's identifier.</param>
    /// <param name="page">Page number, starting at 1.</param>
    /// <param name="size">Items per page, at most 100.</param>
    /// <param name="filter">Optional filter, e.g. <c>createdAt ge '2026-01-01' and key eq 'phone'</c>: eq, ne, gt, ge, lt, le, contains, startswith, endswith, in, and/or/not, parentheses.</param>
    /// <param name="sort">Optional sort fields, "-" for descending, e.g. <c>-createdAt</c>; the default is newest first.</param>
    /// <response code="200">The page: items plus paging information.</response>
    /// <response code="400">The user does not exist, or page / size is invalid.</response>
    /// <response code="401">No valid access token, or the session was ended.</response>
    /// <response code="403">The caller lacks the SUPER_ADMIN / SYSTEM_MANAGER role or the UserMetaDatas.List permission.</response>
    /// <response code="429">Too many requests from this client; retry after the period in the message.</response>
    [HttpGet("user/{userId}/page/{page}/size/{size}")]
    public async Task<IActionResult> GetPaginateByUser([FromRoute] Guid userId, [FromRoute] int page, [FromRoute] int size, [FromQuery] string? filter = null, [FromQuery] string? sort = null, CancellationToken cancellationToken = default)
        => Ok(await _mediator.Send(new GetPaginateUserMetaDataByUserQuery { UserId = userId, Page = page, Size = size, Filter = filter, Sort = sort }, cancellationToken));

    /// <summary>
    /// Adds a metadata value to a user.
    /// </summary>
    /// <response code="200">The value was added; the body holds it.</response>
    /// <response code="400">Validation failed, or the user already has a value for this key.</response>
    /// <response code="401">No valid access token, or the session was ended.</response>
    /// <response code="403">The caller lacks the SUPER_ADMIN / SYSTEM_MANAGER role or the UserMetaDatas.Create permission.</response>
    /// <response code="429">Too many requests from this client; retry after the period in the message.</response>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateUserMetaDataCommand command, CancellationToken cancellationToken = default)
        => Ok(await _mediator.Send(command, cancellationToken));

    /// <summary>
    /// Removes a metadata value from a user.
    /// </summary>
    /// <param name="id">The value's identifier.</param>
    /// <response code="204">The value was removed.</response>
    /// <response code="400">The value does not exist.</response>
    /// <response code="401">No valid access token, or the session was ended.</response>
    /// <response code="403">The caller lacks the SUPER_ADMIN / SYSTEM_MANAGER role or the UserMetaDatas.Delete permission.</response>
    /// <response code="429">Too many requests from this client; retry after the period in the message.</response>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete([FromRoute] Guid id, CancellationToken cancellationToken = default)
    {
        await _mediator.Send(new DeleteUserMetaDataCommand { Id = id }, cancellationToken);
        return NoContent();
    }
}
