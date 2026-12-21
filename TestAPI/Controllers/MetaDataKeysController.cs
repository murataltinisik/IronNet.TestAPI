using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using TestAPI.Business.Features.MetaDataKeys.Commands.Create;
using TestAPI.Business.Features.MetaDataKeys.Commands.Delete;
using TestAPI.Business.Features.MetaDataKeys.Commands.Restore;
using TestAPI.Business.Features.MetaDataKeys.Commands.Update;
using TestAPI.Business.Features.MetaDataKeys.Queries.GetLookup;
using TestAPI.Business.Features.MetaDataKeys.Queries.GetPaginate;

namespace TestAPI.Controllers;

/// <summary>
/// Metadata keys: the fields (e.g. "Department", "Phone") that can be attached to users as metadata.
/// </summary>
/// <remarks>
/// Errors use the shared error body (message, errors, errorType, traceId). Every route can also answer
/// 403 when the caller's IP is blacklisted and 500 on an unexpected server error.
/// </remarks>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class MetaDataKeysController : ControllerBase
{
    private readonly IMediator _mediator;

    public MetaDataKeysController(IMediator mediator)
        => _mediator = mediator;

    /// <summary>
    /// Returns one page of metadata keys. Cached.
    /// </summary>
    /// <param name="page">Page number, starting at 1.</param>
    /// <param name="size">Items per page, at most 100.</param>
    /// <param name="filter">Optional filter, e.g. <c>createdAt ge '2026-01-01' and key startswith 'profile'</c>: eq, ne, gt, ge, lt, le, contains, startswith, endswith, in, and/or/not, parentheses.</param>
    /// <param name="sort">Optional sort fields, "-" for descending, e.g. <c>-createdAt</c>; the default is newest first.</param>
    /// <response code="200">The page: items plus paging information.</response>
    /// <response code="400">Page or size is invalid, the size is above 100, or the filter or sort is invalid.</response>
    /// <response code="401">No valid access token, or the session was ended.</response>
    /// <response code="403">The caller lacks the SUPER_ADMIN / SYSTEM_MANAGER role.</response>
    [HttpGet("page/{page}/size/{size}")]
    public async Task<IActionResult> GetPaginate([FromRoute] int page, [FromRoute] int size, [FromQuery] string? filter = null, [FromQuery] string? sort = null, CancellationToken cancellationToken = default)
        => Ok(await _mediator.Send(new GetPaginateMetaDataKeyQuery { Page = page, Size = size, Filter = filter, Sort = sort }, cancellationToken));

    /// <summary>
    /// Returns every metadata key as a short list for drop-downs. Cached.
    /// </summary>
    /// <response code="200">The keys.</response>
    /// <response code="401">No valid access token, or the session was ended.</response>
    /// <response code="403">The caller lacks the SUPER_ADMIN / SYSTEM_MANAGER role.</response>
    [HttpGet("lookup")]
    public async Task<IActionResult> GetLookup(CancellationToken cancellationToken = default)
        => Ok(await _mediator.Send(new GetLookupMetaDataKeyQuery(), cancellationToken));

    /// <summary>
    /// Creates a metadata key.
    /// </summary>
    /// <response code="200">The key was created; the body holds it.</response>
    /// <response code="400">Validation failed or a key with the same name exists.</response>
    /// <response code="401">No valid access token, or the session was ended.</response>
    /// <response code="403">The caller lacks the SUPER_ADMIN / SYSTEM_MANAGER role or the MetaDataKey.Create permission.</response>
    /// <response code="429">Too many requests from this client; retry after the period in the message.</response>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateMetaDataKeyCommand command, CancellationToken cancellationToken = default)
        => Ok(await _mediator.Send(command, cancellationToken));

    /// <summary>
    /// Updates a metadata key.
    /// </summary>
    /// <param name="id">The key's identifier.</param>
    /// <response code="202">The key was updated; the body holds it.</response>
    /// <response code="400">Validation failed, the key does not exist, or another key has the same name.</response>
    /// <response code="401">No valid access token, or the session was ended.</response>
    /// <response code="403">The caller lacks the SUPER_ADMIN / SYSTEM_MANAGER role or the MetaDataKey.Update permission.</response>
    /// <response code="429">Too many requests from this client; retry after the period in the message.</response>
    [HttpPut("{id}")]
    public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateMetaDataKeyCommand command, CancellationToken cancellationToken = default)
    {
        command.Id = id;
        return Accepted(await _mediator.Send(command, cancellationToken));
    }

    /// <summary>
    /// Deletes a metadata key (soft delete; it can be restored).
    /// </summary>
    /// <param name="id">The key's identifier.</param>
    /// <response code="204">The key was deleted.</response>
    /// <response code="400">The key does not exist.</response>
    /// <response code="401">No valid access token, or the session was ended.</response>
    /// <response code="403">The caller lacks the SUPER_ADMIN / SYSTEM_MANAGER role or the MetaDataKey.Delete permission.</response>
    /// <response code="429">Too many requests from this client; retry after the period in the message.</response>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete([FromRoute] Guid id, CancellationToken cancellationToken = default)
    {
        await _mediator.Send(new DeleteMetaDataKeyCommand { Id = id }, cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Restores a deleted metadata key.
    /// </summary>
    /// <param name="id">The key's identifier.</param>
    /// <response code="202">The key was restored; the body holds it.</response>
    /// <response code="400">The key does not exist or is not deleted.</response>
    /// <response code="401">No valid access token, or the session was ended.</response>
    /// <response code="403">The caller lacks the SUPER_ADMIN / SYSTEM_MANAGER role or the MetaDataKey.Restore permission.</response>
    /// <response code="429">Too many requests from this client; retry after the period in the message.</response>
    [HttpPatch("{id}/restore")]
    public async Task<IActionResult> Restore([FromRoute] Guid id, CancellationToken cancellationToken = default)
        => Accepted(await _mediator.Send(new RestoreMetaDataKeyCommand { Id = id }, cancellationToken));
}
