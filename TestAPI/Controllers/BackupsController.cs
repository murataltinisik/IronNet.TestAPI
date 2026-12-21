using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using TestAPI.Business.Features.Backups.Commands.Create;
using TestAPI.Business.Features.Backups.Queries.Download;
using TestAPI.Business.Features.Backups.Queries.GetPaginate;

namespace TestAPI.Controllers;

/// <summary>
/// Full backups (database export plus the wwwroot and storage folders, in one zip): create, list and download.
/// </summary>
/// <remarks>
/// Errors use the shared error body (message, errors, errorType, traceId). Every route can also answer
/// 403 when the caller's IP is blacklisted and 500 on an unexpected server error.
/// </remarks>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class BackupsController : ControllerBase
{
    private readonly IMediator _mediator;

    public BackupsController(IMediator mediator)
        => _mediator = mediator;

    /// <summary>
    /// Creates a full backup of the database, wwwroot and storage folders as a single zip archive.
    /// The request waits until the archive is written, which can take a while for large databases.
    /// </summary>
    /// <response code="200">The backup was created; the body holds its file name, size, type and how long it took.</response>
    /// <response code="400">Validation failed, or the signed-in user does not exist or is inactive or locked.</response>
    /// <response code="401">No valid access token, or the session was ended.</response>
    /// <response code="403">The caller lacks the SUPER_ADMIN / SYSTEM_MANAGER role or the Backups.Create permission.</response>
    /// <response code="429">Too many requests from this client; retry after the period in the message.</response>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateBackupCommand command, CancellationToken cancellationToken = default)
        => Ok(await _mediator.Send(command, cancellationToken));

    /// <summary>
    /// Returns one page of backups, newest first. Cached.
    /// </summary>
    /// <param name="page">Page number, starting at 1.</param>
    /// <param name="size">Items per page, at most 100.</param>
    /// <param name="filter">Optional filter, e.g. <c>createdAt ge '2026-01-01' and status eq 'Running'</c>: eq, ne, gt, ge, lt, le, contains, startswith, endswith, in, and/or/not, parentheses.</param>
    /// <param name="sort">Optional sort fields, "-" for descending, e.g. <c>-createdAt</c>; the default is newest first.</param>
    /// <response code="200">The page: items plus paging information.</response>
    /// <response code="400">Page or size is invalid, the size is above 100, or the filter or sort is invalid.</response>
    /// <response code="401">No valid access token, or the session was ended.</response>
    /// <response code="403">The caller lacks the SUPER_ADMIN / SYSTEM_MANAGER role or the Backups.List permission.</response>
    [HttpGet("page/{page:int}/size/{size:int}")]
    public async Task<IActionResult> GetPaginate([FromRoute] int page, [FromRoute] int size, [FromQuery] string? filter = null, [FromQuery] string? sort = null, CancellationToken cancellationToken = default)
        => Ok(await _mediator.Send(new GetPaginateBackupQuery { Page = page, Size = size, Filter = filter, Sort = sort }, cancellationToken));

    /// <summary>
    /// Downloads the zip archive of a backup.
    /// </summary>
    /// <param name="id">The backup's identifier.</param>
    /// <response code="200">The archive (Content-Disposition: attachment).</response>
    /// <response code="400">The backup does not exist, or its file is missing from the backups folder.</response>
    /// <response code="401">No valid access token, or the session was ended.</response>
    /// <response code="403">The caller lacks the SUPER_ADMIN / SYSTEM_MANAGER role or the Backups.Download permission.</response>
    /// <response code="429">Too many requests from this client; retry after the period in the message.</response>
    [HttpGet("{id:guid}/download")]
    public async Task<IActionResult> Download([FromRoute] Guid id, CancellationToken cancellationToken = default)
    {
        DownloadBackupResponse response = await _mediator.Send(new DownloadBackupQuery { Id = id }, cancellationToken);
        return File(response.FileBytes!, response.ContentType!, response.FileName);
    }
}
