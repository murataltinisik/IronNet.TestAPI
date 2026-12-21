using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using TestAPI.Business.Features.LoginHistories.Queries.GetPaginate;
using TestAPI.Entity.Enums;

namespace TestAPI.Controllers;

/// <summary>
/// Login history: every sign-in attempt with its result, IP address, device, browser and operating system.
/// </summary>
/// <remarks>
/// Errors use the shared error body (message, errors, errorType, traceId). Every route can also answer
/// 403 when the caller's IP is blacklisted and 500 on an unexpected server error.
/// </remarks>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class LoginHistoriesController : ControllerBase
{
    private readonly IMediator _mediator;

    public LoginHistoriesController(IMediator mediator)
        => _mediator = mediator;

    /// <summary>
    /// Returns one page of login attempts, optionally only those of one user and/or one result. Cached.
    /// Users see only their own attempts; a SUPER_ADMIN may name another user. Needs a signed-in user.
    /// </summary>
    /// <param name="page">Page number, starting at 1.</param>
    /// <param name="size">Items per page, at most 100.</param>
    /// <param name="userId">Only this user's attempts (optional).</param>
    /// <param name="status">Only attempts with this result (optional).</param>
    /// <param name="filter">Optional filter, e.g. <c>createdAt ge '2026-01-01' and browser contains 'Chrome'</c>: eq, ne, gt, ge, lt, le, contains, startswith, endswith, in, and/or/not, parentheses.</param>
    /// <param name="sort">Optional sort fields, "-" for descending, e.g. <c>-createdAt</c>; the default is newest first.</param>
    /// <response code="200">The page: items plus paging information.</response>
    /// <response code="400">Page or size is invalid, the size is above 100, or the filter or sort is invalid.</response>
    /// <response code="401">No valid access token, or the session was ended.</response>
    [HttpGet("page/{page}/size/{size}")]
    public async Task<IActionResult> GetPaginate(
        [FromRoute] int page,
        [FromRoute] int size,
        [FromQuery] Guid? userId,
        [FromQuery] LoginStatusType? status,
        [FromQuery] string? filter = null,
        [FromQuery] string? sort = null,
        CancellationToken cancellationToken = default)
        => Ok(await _mediator.Send(new GetPaginateLoginHistoryQuery
        {
            Page = page,
            Size = size,
            UserId = userId,
            Status = status,
            Filter = filter,
            Sort = sort
        }, cancellationToken));
}
