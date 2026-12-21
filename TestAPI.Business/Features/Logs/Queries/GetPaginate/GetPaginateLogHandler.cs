using AutoMapper;
using IronNet.Core.Pagination;
using MediatR;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Entity;
using TestAPI.Business.Features.Logs.Queries;

namespace TestAPI.Business.Features.Logs.Queries.GetPaginate;

public class GetPaginateLogHandler : IRequestHandler<GetPaginateLogQuery, PaginateResponse<GetPaginateLogQueryItemDto>>
{
    private readonly IMapper _mapper;
    private readonly ILogRepository _logRepository;

    public GetPaginateLogHandler(IMapper mapper, ILogRepository logRepository)
    {
        _mapper = mapper;
        _logRepository = logRepository;
    }

    public async Task<PaginateResponse<GetPaginateLogQueryItemDto>> Handle(GetPaginateLogQuery request, CancellationToken cancellationToken)
    {
        // Fetch the requested page of log entries ordered by creation date descending
        // so the most recent entries appear first.
        Paginate<Log, int> dataSource = await _logRepository.PaginateAsync(
            page: request.Page,
            size: request.Size,
            predicate: LogQueryFields.Fields.Filter(request.Filter),
            orderBy: LogQueryFields.Fields.Sort(request.Sort) ?? (source => source.OrderByDescending(x => x.CreatedAt)),
            cancellationToken: cancellationToken);

        // Project the paginated entity result into the DTO envelope and return.
        return _mapper.Map<PaginateResponse<GetPaginateLogQueryItemDto>>(dataSource);
    }
}