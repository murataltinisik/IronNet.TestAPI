using AutoMapper;
using IronNet.Core.Pagination;
using TestAPI.Business.Features.AuditLogs.Queries.GetPaginate;
using TestAPI.Business.Features.AuditLogs.Queries.GetPaginateByUser;
using TestAPI.Entity;

namespace TestAPI.Business.Features.AuditLogs.Mappings;

public class AuditLogProfile : Profile
{
    public AuditLogProfile()
    {
        CreateMap<AuditLog, GetPaginateAuditLogQueryItemDto>();
        CreateMap<Paginate<AuditLog, Guid>, PaginateResponse<GetPaginateAuditLogQueryItemDto>>();
        
        CreateMap<AuditLog, GetPaginateByUserAuditLogQueryItemDto>();
        CreateMap<Paginate<AuditLog, Guid>, PaginateResponse<GetPaginateByUserAuditLogQueryItemDto>>();
    }
}