using AutoMapper;
using IronNet.Core.Pagination;
using MediatR;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Entity;
using TestAPI.Business.Features.UserSettings.Queries;

namespace TestAPI.Business.Features.UserSettings.Queries.GetPaginate;

public class GetPaginateUserSettingHandler : IRequestHandler<GetPaginateUserSettingQuery, PaginateResponse<GetPaginateUserSettingQueryItemDto>>
{
    private readonly IMapper _mapper;
    private readonly IUserSettingRepository _userSettingRepository;

    public GetPaginateUserSettingHandler(IMapper mapper, IUserSettingRepository userSettingRepository)
    {
        _mapper = mapper;
        _userSettingRepository = userSettingRepository;
    }

    public async Task<PaginateResponse<GetPaginateUserSettingQueryItemDto>> Handle(GetPaginateUserSettingQuery request, CancellationToken cancellationToken)
    {
        // Fetch paginated user setting records, optionally filtered by user id.
        Paginate<UserSetting, Guid> userSettings = await _userSettingRepository.PaginateAsync(
            page: request.Page,
            size: request.Size,
            predicate: UserSettingQueryFields.Fields.Filter(request.Filter),
            orderBy: UserSettingQueryFields.Fields.Sort(request.Sort) ?? (x => x.OrderByDescending(x => x.CreatedAt)),
            cancellationToken: cancellationToken
        );

        // Map the paginated result to the response DTO.
        return _mapper.Map<PaginateResponse<GetPaginateUserSettingQueryItemDto>>(userSettings);
    }
}