using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using TestAPI.Business.Features.UserRoles.Commands.Create;
using TestAPI.Business.Features.UserRoles.Commands.Delete;

namespace TestAPI.Controllers;

/// <summary>
/// Roles assigned directly to users.
/// </summary>
/// <remarks>
/// Errors use the shared error body (message, errors, errorType, traceId). Every route can also answer
/// 403 when the caller's IP is blacklisted and 500 on an unexpected server error.
/// </remarks>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class UserRolesController : ControllerBase
{
    private readonly IMediator _mediator;

    public UserRolesController(IMediator mediator)
        => _mediator = mediator;

    /// <summary>
    /// Assigns a role to a user.
    /// </summary>
    /// <response code="200">The role was assigned; the body holds the assignment.</response>
    /// <response code="400">Validation failed, the user or the role does not exist, or the user already has it.</response>
    /// <response code="401">No valid access token, or the session was ended.</response>
    /// <response code="403">The caller lacks the SUPER_ADMIN role or the UserRoles.Create permission.</response>
    /// <response code="429">Too many requests from this client; retry after the period in the message.</response>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateUserRoleCommand command, CancellationToken cancellationToken = default)
        => Ok(await _mediator.Send(command, cancellationToken));

    /// <summary>
    /// Takes a role away from a user.
    /// </summary>
    /// <param name="id">The assignment's identifier.</param>
    /// <response code="204">The assignment was removed.</response>
    /// <response code="400">The assignment does not exist.</response>
    /// <response code="401">No valid access token, or the session was ended.</response>
    /// <response code="403">The caller lacks the SUPER_ADMIN role or the UserRoles.Delete permission.</response>
    /// <response code="429">Too many requests from this client; retry after the period in the message.</response>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete([FromRoute] Guid id, CancellationToken cancellationToken = default)
    {
        await _mediator.Send(new DeleteUserRoleCommand { Id = id }, cancellationToken);
        return NoContent();
    }
}
