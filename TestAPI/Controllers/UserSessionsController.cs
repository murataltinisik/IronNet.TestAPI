using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using TestAPI.Business.Features.UserSessions.Commands.RemoteLogout;
using TestAPI.Business.Features.UserSessions.Queries.GetPaginate;

namespace TestAPI.Controllers;

/// <summary>
/// Active sessions (signed-in devices): list them and sign a device out remotely.
/// </summary>
/// <remarks>
/// Errors use the shared error body (message, errors, errorType, traceId). Every route can also answer
/// 403 when the caller's IP is blacklisted and 500 on an unexpected server error.
/// </remarks>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class UserSessionsController : ControllerBase
{
    private readonly IMediator _mediator;

    public UserSessionsController(IMediator mediator)
        => _mediator = mediator;

    /// <summary>
    /// Returns one page of active sessions with their user, IP address, device, browser and sign-in time.
    /// </summary>
    /// <param name="page">Page number, starting at 1.</param>
    /// <param name="size">Items per page, at most 100.</param>
    /// <response code="200">The sessions.</response>
    /// <response code="400">Page or size is invalid, or the size is above 100.</response>
    /// <response code="401">No valid access token, or the session was ended.</response>
    /// <response code="403">The caller lacks the SUPER_ADMIN / USER_MANAGER role or the Sessions.List permission.</response>
    /// <response code="429">Too many requests from this client; retry after the period in the message.</response>
    [HttpGet("page/{page}/size/{size}")]
    [ProducesResponseType(typeof(IEnumerable<GetPaginateSessionQueryItemDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPaginate([FromRoute] int page, [FromRoute] int size, CancellationToken cancellationToken = default)
        => Ok(await _mediator.Send(new GetPaginateSessionQuery { Page = page, Size = size }, cancellationToken));

    /// <summary>
    /// Signs a session out remotely: its tokens are rejected from the next request on, even before they expire.
    /// </summary>
    /// <param name="historyId">The login history identifier of the session.</param>
    /// <response code="200">The session was ended.</response>
    /// <response code="400">The session (login record) does not exist.</response>
    /// <response code="401">No valid access token, or the session was ended.</response>
    /// <response code="403">The caller lacks the SUPER_ADMIN / USER_MANAGER role or the Sessions.RemoteLogout permission.</response>
    /// <response code="429">Too many requests from this client; retry after the period in the message.</response>
    [HttpPost("{historyId:guid}/logout")]
    [ProducesResponseType(typeof(RemoteLogoutSessionResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> RemoteLogout([FromRoute] Guid historyId, CancellationToken cancellationToken = default)
        => Ok(await _mediator.Send(new RemoteLogoutSessionCommand { HistoryId = historyId }, cancellationToken));
}
