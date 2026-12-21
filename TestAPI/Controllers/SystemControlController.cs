using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using TestAPI.Business.Features.SystemControl.Commands.DisableMaintenance;
using TestAPI.Business.Features.SystemControl.Commands.EnableMaintenance;
using TestAPI.Business.Features.SystemControl.Queries.GetSystemInfo;

namespace TestAPI.Controllers;

/// <summary>
/// System status and maintenance mode (while it is on, the API answers ordinary requests with a maintenance response).
/// </summary>
/// <remarks>
/// Errors use the shared error body (message, errors, errorType, traceId). Every route can also answer
/// 403 when the caller's IP is blacklisted and 500 on an unexpected server error.
/// </remarks>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class SystemControlController : ControllerBase
{
    private readonly IMediator _mediator;

    public SystemControlController(IMediator mediator)
        => _mediator = mediator;

    /// <summary>
    /// Returns system information: application, server, runtime, time, database and cache details.
    /// Note: the query is marked anonymous, so this route currently answers without a token.
    /// </summary>
    /// <response code="200">The system information.</response>
    [HttpGet("info")]
    public async Task<IActionResult> GetSystemInfo(CancellationToken cancellationToken = default)
        => Ok(await _mediator.Send(new GetSystemInfoQuery(), cancellationToken));

    /// <summary>
    /// Turns maintenance mode on, now or for a planned downtime.
    /// </summary>
    /// <response code="202">Maintenance mode is on.</response>
    /// <response code="400">Validation failed (e.g. a planned time in the past).</response>
    /// <response code="401">No valid access token, or the session was ended.</response>
    /// <response code="403">The caller lacks the SUPER_ADMIN / SYSTEM_MANAGER role or the System.Maintenance permission.</response>
    /// <response code="429">Too many requests from this client; retry after the period in the message.</response>
    [HttpPost("maintenance/enable")]
    public async Task<IActionResult> EnableMaintenance([FromBody] EnableMaintenanceCommand command, CancellationToken cancellationToken = default)
        => Accepted(await _mediator.Send(command, cancellationToken));

    /// <summary>
    /// Turns maintenance mode off; the API serves requests normally again.
    /// </summary>
    /// <response code="202">Maintenance mode is off.</response>
    /// <response code="401">No valid access token, or the session was ended.</response>
    /// <response code="403">The caller lacks the SUPER_ADMIN / SYSTEM_MANAGER role or the System.Maintenance permission.</response>
    /// <response code="429">Too many requests from this client; retry after the period in the message.</response>
    [HttpPost("maintenance/disable")]
    public async Task<IActionResult> DisableMaintenance(CancellationToken cancellationToken = default)
        => Accepted(await _mediator.Send(new DisableMaintenanceCommand(), cancellationToken));
}
