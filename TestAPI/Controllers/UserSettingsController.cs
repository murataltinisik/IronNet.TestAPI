using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using TestAPI.Business.Features.UserSettings.Commands.Create;
using TestAPI.Business.Features.UserSettings.Commands.Delete;
using TestAPI.Business.Features.UserSettings.Queries.GetPaginate;
using TestAPI.Business.Features.UserSettings.Queries.GetPaginateByUser;

namespace TestAPI.Controllers;

/// <summary>
/// User settings (e.g. language, theme): every user manages their own; administrators can list all.
/// </summary>
/// <remarks>
/// Errors use the shared error body (message, errors, errorType, traceId). Every route can also answer
/// 403 when the caller's IP is blacklisted and 500 on an unexpected server error.
/// </remarks>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class UserSettingsController : ControllerBase
{
    private readonly IMediator _mediator;

    public UserSettingsController(IMediator mediator)
        => _mediator = mediator;

    /// <summary>
    /// Returns one page of all users' settings (administration). Cached.
    /// </summary>
    /// <param name="page">Page number, starting at 1.</param>
    /// <param name="size">Items per page, at most 100.</param>
    /// <param name="filter">Optional filter, e.g. <c>createdAt ge '2026-01-01' and key eq 'Language'</c>: eq, ne, gt, ge, lt, le, contains, startswith, endswith, in, and/or/not, parentheses.</param>
    /// <param name="sort">Optional sort fields, "-" for descending, e.g. <c>-createdAt</c>; the default is newest first.</param>
    /// <response code="200">The page: items plus paging information.</response>
    /// <response code="400">Page or size is invalid, the size is above 100, or the filter or sort is invalid.</response>
    /// <response code="401">No valid access token, or the session was ended.</response>
    /// <response code="403">The caller lacks the SUPER_ADMIN role or the UserSettings.List permission.</response>
    /// <response code="429">Too many requests from this client; retry after the period in the message.</response>
    [HttpGet("page/{page}/size/{size}")]
    public async Task<IActionResult> GetPaginate([FromRoute] int page, [FromRoute] int size, [FromQuery] string? filter = null, [FromQuery] string? sort = null, CancellationToken cancellationToken = default)
        => Ok(await _mediator.Send(new GetPaginateUserSettingQuery { Page = page, Size = size, Filter = filter, Sort = sort }, cancellationToken));

    /// <summary>
    /// Returns one page of the signed-in user's own settings.
    /// </summary>
    /// <param name="page">Page number, starting at 1.</param>
    /// <param name="size">Items per page, at most 100.</param>
    /// <param name="filter">Optional filter, e.g. <c>createdAt ge '2026-01-01' and key eq 'Language'</c>: eq, ne, gt, ge, lt, le, contains, startswith, endswith, in, and/or/not, parentheses.</param>
    /// <param name="sort">Optional sort fields, "-" for descending, e.g. <c>-createdAt</c>; the default is newest first.</param>
    /// <response code="200">The page: items plus paging information.</response>
    /// <response code="400">Page or size is invalid, the size is above 100, or the filter or sort is invalid.</response>
    /// <response code="401">No valid access token, or the session was ended.</response>
    /// <response code="429">Too many requests from this client; retry after the period in the message.</response>
    [HttpGet("by-user/page/{page}/size/{size}")]
    public async Task<IActionResult> GetPaginateByUser([FromRoute] int page, [FromRoute] int size, [FromQuery] string? filter = null, [FromQuery] string? sort = null, CancellationToken cancellationToken = default)
        => Ok(await _mediator.Send(new GetPaginateUserSettingByUserQuery { Page = page, Size = size, Filter = filter, Sort = sort }, cancellationToken));

    /// <summary>
    /// Adds a setting for the signed-in user.
    /// </summary>
    /// <response code="200">The setting was added; the body holds it.</response>
    /// <response code="400">Validation failed, or the user already has this setting.</response>
    /// <response code="401">No valid access token, or the session was ended.</response>
    /// <response code="429">Too many requests from this client; retry after the period in the message.</response>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateUserSettingCommand command, CancellationToken cancellationToken = default)
        => Ok(await _mediator.Send(command, cancellationToken));

    /// <summary>
    /// Deletes one of the signed-in user's settings.
    /// </summary>
    /// <param name="id">The setting's identifier.</param>
    /// <response code="204">The setting was deleted.</response>
    /// <response code="400">The setting does not exist or belongs to another user.</response>
    /// <response code="401">No valid access token, or the session was ended.</response>
    /// <response code="429">Too many requests from this client; retry after the period in the message.</response>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete([FromRoute] Guid id, CancellationToken cancellationToken = default)
    {
        await _mediator.Send(new DeleteUserSettingCommand { Id = id }, cancellationToken);
        return NoContent();
    }
}
