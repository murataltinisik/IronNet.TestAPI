using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using TestAPI.Business.Features.ApiKeys.Commands.Create;
using TestAPI.Business.Features.ApiKeys.Commands.Regenerate;
using TestAPI.Business.Features.ApiKeys.Commands.SendApiKeyCode;
using TestAPI.Business.Features.ApiKeys.Commands.UpdateStatus;
using TestAPI.Business.Features.ApiKeys.Queries.GetPaginate;

namespace TestAPI.Controllers;

/// <summary>
/// API keys for machine-to-machine access: list, create, enable/disable and regenerate (with an e-mailed code).
/// </summary>
/// <remarks>
/// Errors use the shared error body (message, errors, errorType, traceId). Every route can also answer
/// 403 when the caller's IP is blacklisted and 500 on an unexpected server error.
/// </remarks>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class ApiKeysController : ControllerBase
{
    private readonly IMediator _mediator;

    public ApiKeysController(IMediator mediator)
        => _mediator = mediator;

    /// <summary>
    /// Returns one page of API keys (name, status, expiry, last use; never the secret). Cached.
    /// </summary>
    /// <param name="page">Page number, starting at 1.</param>
    /// <param name="size">Items per page, at most 100.</param>
    /// <param name="filter">Optional filter, e.g. <c>createdAt ge '2026-01-01' and isActive eq true</c>: eq, ne, gt, ge, lt, le, contains, startswith, endswith, in, and/or/not, parentheses.</param>
    /// <param name="sort">Optional sort fields, "-" for descending, e.g. <c>-createdAt</c>; the default is newest first.</param>
    /// <response code="200">The page: items plus paging information.</response>
    /// <response code="400">Page or size is invalid, the size is above 100, or the filter or sort is invalid.</response>
    /// <response code="401">No valid access token, or the session was ended.</response>
    /// <response code="403">The caller lacks the SUPER_ADMIN role or the ApiKeys.List permission.</response>
    [HttpGet("page/{page}/size/{size}")]
    public async Task<IActionResult> GetPaginate([FromRoute] int page, [FromRoute] int size, [FromQuery] string? filter = null, [FromQuery] string? sort = null, CancellationToken cancellationToken = default)
        => Ok(await _mediator.Send(new GetPaginateApiKeyQuery { Page = page, Size = size, Filter = filter, Sort = sort }, cancellationToken));

    /// <summary>
    /// Creates an API key with a name and an optional expiry date.
    /// The secret is returned only in this response (only its hash is stored); store it right away.
    /// </summary>
    /// <response code="200">The key was created; the body holds its id, name and the full key (prefix.secret), shown once.</response>
    /// <response code="400">Validation failed (name missing, expiry in the past).</response>
    /// <response code="401">No valid access token, or the session was ended.</response>
    /// <response code="403">The caller lacks the SUPER_ADMIN role or the ApiKeys.Create permission.</response>
    /// <response code="429">Too many requests from this client; retry after the period in the message.</response>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateApiKeyCommand command, CancellationToken cancellationToken = default)
        => Ok(await _mediator.Send(command, cancellationToken));

    /// <summary>
    /// Enables or disables an API key. A disabled key is rejected on its next use; the change is audit-logged.
    /// </summary>
    /// <param name="id">The API key's identifier.</param>
    /// <response code="202">The status was changed; the body holds the updated key.</response>
    /// <response code="400">Validation failed or the key does not exist.</response>
    /// <response code="401">No valid access token, or the session was ended.</response>
    /// <response code="403">The caller lacks the SUPER_ADMIN role or the ApiKeys.UpdateStatus permission.</response>
    /// <response code="429">Too many requests from this client; retry after the period in the message.</response>
    [HttpPatch("{id}/status")]
    public async Task<IActionResult> UpdateStatus([FromRoute] Guid id, [FromBody] UpdateStatusApiKeyCommand command, CancellationToken cancellationToken = default)
    {
        command.Id = id;
        return Accepted(await _mediator.Send(command, cancellationToken));
    }

    /// <summary>
    /// Sends a one-time code to the signed-in user's e-mail; the code is required to regenerate a key.
    /// </summary>
    /// <response code="200">The code was sent.</response>
    /// <response code="400">The user is inactive or locked.</response>
    /// <response code="401">No valid access token was sent.</response>
    /// <response code="429">Too many requests from this client; retry after the period in the message.</response>
    [HttpPost("send-code")]
    public async Task<IActionResult> SendCode(CancellationToken cancellationToken = default)
        => Ok(await _mediator.Send(new SendApiKeyCodeCommand(), cancellationToken));

    /// <summary>
    /// Issues a new secret for an API key; the old secret stops working at once.
    /// Requires the code from <c>send-code</c>; the new secret is returned only in this response.
    /// </summary>
    /// <param name="id">The API key's identifier.</param>
    /// <response code="202">The key was regenerated; the body holds the new key, its prefix and expiry (the key is shown once).</response>
    /// <response code="400">The code is missing, wrong or expired, or the key does not exist.</response>
    /// <response code="429">Too many requests from this client; retry after the period in the message.</response>
    [HttpPatch("{id}/regenerate")]
    public async Task<IActionResult> Regenerate([FromRoute] Guid id, [FromBody] RegenerateApiKeyCommand command, CancellationToken cancellationToken = default)
    {
        command.Id = id;
        return Accepted(await _mediator.Send(command, cancellationToken));
    }
}
