using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using TestAPI.Business.Features.AuditLogs.Queries.Export;
using TestAPI.Business.Features.AuditLogs.Queries.GetPaginate;
using TestAPI.Business.Features.AuditLogs.Queries.GetPaginateByUser;

namespace TestAPI.Controllers;

/// <summary>
/// Audit trail of data changes (who changed what, with the previous and new values): browse and export.
/// </summary>
/// <remarks>
/// Errors use the shared error body (message, errors, errorType, traceId). Every route can also answer
/// 403 when the caller's IP is blacklisted and 500 on an unexpected server error.
/// </remarks>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class AuditLogsController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuditLogsController(IMediator mediator)
        => _mediator = mediator;

    /// <summary>
    /// Returns one page of audit records, newest first. Cached for 30 seconds.
    /// </summary>
    /// <param name="page">Page number, starting at 1.</param>
    /// <param name="size">Items per page, at most 100.</param>
    /// <param name="filter">Optional filter, e.g. <c>createdAt ge '2026-01-01' and action eq 'Delete'</c>: eq, ne, gt, ge, lt, le, contains, startswith, endswith, in, and/or/not, parentheses.</param>
    /// <param name="sort">Optional sort fields, "-" for descending, e.g. <c>-createdAt</c>; the default is newest first.</param>
    /// <response code="200">The page: items plus paging information.</response>
    /// <response code="400">Page or size is invalid, the size is above 100, or the filter or sort is invalid.</response>
    /// <response code="401">No valid access token, or the session was ended.</response>
    /// <response code="403">The caller lacks the SUPER_ADMIN role or the AuditLogs.List permission.</response>
    [HttpGet("page/{page}/size/{size}")]
    public async Task<IActionResult> GetPaginate([FromRoute] int page, [FromRoute] int size, [FromQuery] string? filter = null, [FromQuery] string? sort = null, CancellationToken cancellationToken = default)
        => Ok(await _mediator.Send(new GetPaginateAuditLogQuery { Page = page, Size = size, Filter = filter, Sort = sort }, cancellationToken));

    /// <summary>
    /// Returns one page of the audit records of a single user (the changes that user made). Cached for 30 seconds.
    /// </summary>
    /// <param name="userId">The user's identifier.</param>
    /// <param name="page">Page number, starting at 1.</param>
    /// <param name="size">Items per page, at most 100.</param>
    /// <param name="filter">Optional filter, e.g. <c>createdAt ge '2026-01-01' and entityName eq 'User'</c>: eq, ne, gt, ge, lt, le, contains, startswith, endswith, in, and/or/not, parentheses.</param>
    /// <param name="sort">Optional sort fields, "-" for descending, e.g. <c>-createdAt</c>; the default is newest first.</param>
    /// <response code="200">The page: items plus paging information.</response>
    /// <response code="400">The user does not exist, or page / size is invalid.</response>
    /// <response code="401">No valid access token, or the session was ended.</response>
    /// <response code="403">The caller lacks the SUPER_ADMIN role or the AuditLogs.List permission.</response>
    [HttpGet("user/{userId}/page/{page}/size/{size}")]
    public async Task<IActionResult> GetPaginateByUser([FromRoute] Guid userId, [FromRoute] int page, [FromRoute] int size, [FromQuery] string? filter = null, [FromQuery] string? sort = null, CancellationToken cancellationToken = default)
        => Ok(await _mediator.Send(new GetPaginateByUserAuditLogQuery { UserId = userId, Page = page, Size = size, Filter = filter, Sort = sort }, cancellationToken));

    /// <summary>
    /// Exports the audit records as a downloadable file.
    /// </summary>
    /// <response code="200">The file (Content-Disposition: attachment).</response>
    /// <response code="401">No valid access token, or the session was ended.</response>
    /// <response code="403">The caller lacks the SUPER_ADMIN role or the AuditLogs.List permission.</response>
    /// <response code="429">Too many requests from this client; retry after the period in the message.</response>
    [HttpGet("export")]
    public async Task<IActionResult> Export(CancellationToken cancellationToken = default)
    {
        ExportAuditLogResponse response = await _mediator.Send(new ExportAuditLogQuery(), cancellationToken);
        return File(response.FileContent, response.ContentType, response.FileName);
    }
}
