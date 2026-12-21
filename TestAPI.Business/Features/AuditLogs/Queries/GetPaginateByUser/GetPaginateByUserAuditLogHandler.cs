using AutoMapper;
using IronNet.Core.Interfaces;
using IronNet.Core.Pagination;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Business.Features.Users.Rules;
using TestAPI.Entity;
using TestAPI.Business.Features.AuditLogs.Queries;

namespace TestAPI.Business.Features.AuditLogs.Queries.GetPaginateByUser;

public class GetPaginateByUserAuditLogHandler : IRequestHandler<GetPaginateByUserAuditLogQuery, PaginateResponse<GetPaginateByUserAuditLogQueryItemDto>>
{
    private readonly IMapper _mapper;
    private readonly UserBusinessRules _userBusinessRules;
    private readonly ICurrentUserService _currentUserService;
    private readonly IAuditLogRepository _auditLogRepository;

    public GetPaginateByUserAuditLogHandler(UserBusinessRules userBusinessRules, ICurrentUserService currentUserService, IAuditLogRepository auditLogRepository, IMapper mapper)
    {
        _mapper = mapper;
        _userBusinessRules = userBusinessRules;
        _currentUserService = currentUserService;
        _auditLogRepository = auditLogRepository;
    }

    public async Task<PaginateResponse<GetPaginateByUserAuditLogQueryItemDto>> Handle(GetPaginateByUserAuditLogQuery request, CancellationToken cancellationToken)
    {
        // Resolve the target user: default to the authenticated user's own ID.
        Guid.TryParse(_currentUserService.UserId, out Guid userId);
        
        // Super admins may query any user's verification codes by passing an explicit UserId.
        if (_currentUserService.IsInRole("SUPER_ADMIN"))
            userId = request.UserId;
        
        // Ensure the resolved user exists before querying their verification codes.
        await _userBusinessRules.MustBeByIdAsync(userId, cancellationToken: cancellationToken);
        
        // Fetch paginated audit log entries from the repository.
        Paginate<AuditLog, Guid> auditLogs = await _auditLogRepository.PaginateAsync(
            page: request.Page,
            size: request.Size,
            // Only this user's entries: the user id was read above but never applied, so every user's log came back.
            predicate: AuditLogQueryFields.Fields.Filter(request.Filter, x => x.UserId == userId),
            include: x => x.Include(x => x.User),
            orderBy: AuditLogQueryFields.Fields.Sort(request.Sort) ?? (x => x.OrderByDescending(x => x.CreatedAt)),
            cancellationToken: cancellationToken
        );

        // Map the paginated result to the response DTO.
        return _mapper.Map<PaginateResponse<GetPaginateByUserAuditLogQueryItemDto>>(auditLogs);
    }
}