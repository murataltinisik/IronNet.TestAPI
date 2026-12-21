using AutoMapper;
using IronNet.Core.Pagination;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Entity;
using TestAPI.Business.Features.AuditLogs.Queries;

namespace TestAPI.Business.Features.AuditLogs.Queries.GetPaginate;

public class GetPaginateAuditLogHandler : IRequestHandler<GetPaginateAuditLogQuery, PaginateResponse<GetPaginateAuditLogQueryItemDto>>
{
    private readonly IMapper _mapper;
    private readonly IAuditLogRepository _auditLogRepository;

    public GetPaginateAuditLogHandler(IAuditLogRepository auditLogRepository, IMapper mapper)
    {
        _mapper = mapper;
        _auditLogRepository = auditLogRepository;
    }

    public async Task<PaginateResponse<GetPaginateAuditLogQueryItemDto>> Handle(GetPaginateAuditLogQuery request, CancellationToken cancellationToken)
    {
        // Fetch paginated audit log entries from the repository.
        Paginate<AuditLog, Guid> auditLogs = await _auditLogRepository.PaginateAsync(
            page: request.Page,
            size: request.Size,
            predicate: AuditLogQueryFields.Fields.Filter(request.Filter),
            include: x => x.Include(x => x.User),
            orderBy: AuditLogQueryFields.Fields.Sort(request.Sort) ?? (x => x.OrderByDescending(x => x.CreatedAt)),
            cancellationToken: cancellationToken
        );

        // Map the paginated result to the response DTO.
        return _mapper.Map<PaginateResponse<GetPaginateAuditLogQueryItemDto>>(auditLogs);
    }
}