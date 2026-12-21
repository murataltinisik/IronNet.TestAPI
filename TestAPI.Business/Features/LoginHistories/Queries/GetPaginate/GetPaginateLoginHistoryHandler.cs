using AutoMapper;
using IronNet.Core.Interfaces;
using IronNet.Core.Pagination;
using MediatR;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Entity;
using TestAPI.Business.Features.LoginHistories.Queries;

namespace TestAPI.Business.Features.LoginHistories.Queries.GetPaginate;

public class GetPaginateLoginHistoryHandler : IRequestHandler<GetPaginateLoginHistoryQuery, PaginateResponse<GetPaginateLoginHistoryQueryItemDto>>
{
    private readonly ILoginHistoryRepository _loginHistoryRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly IMapper _mapper;

    public GetPaginateLoginHistoryHandler(
        ILoginHistoryRepository loginHistoryRepository,
        ICurrentUserService currentUserService,
        IMapper mapper)
    {
        _loginHistoryRepository = loginHistoryRepository;
        _currentUserService = currentUserService;
        _mapper = mapper;
    }

    public async Task<PaginateResponse<GetPaginateLoginHistoryQueryItemDto>> Handle(GetPaginateLoginHistoryQuery request, CancellationToken cancellationToken)
    {
        // SUPER_ADMIN can query any user's history via the UserId filter.
        // Everyone else is restricted to their own records regardless of what was sent.
        bool isSuperAdmin = _currentUserService.Roles.Contains("SUPER_ADMIN");
        Guid effectiveUserId = isSuperAdmin && request.UserId.HasValue
            ? request.UserId.Value
            : new Guid(_currentUserService.UserId);

        Paginate<LoginHistory, Guid> loginHistories = await _loginHistoryRepository.PaginateAsync(
            page: request.Page,
            size: request.Size,
            predicate: LoginHistoryQueryFields.Fields.Filter(request.Filter, x =>
                x.UserId == effectiveUserId &&
                (!request.Status.HasValue || x.Status == request.Status.Value)),
            orderBy: LoginHistoryQueryFields.Fields.Sort(request.Sort) ?? (x => x.OrderByDescending(x => x.CreatedAt)),
            cancellationToken: cancellationToken);

        return _mapper.Map<PaginateResponse<GetPaginateLoginHistoryQueryItemDto>>(loginHistories);
    }
}