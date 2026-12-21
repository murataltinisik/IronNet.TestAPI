using AutoMapper;
using IronNet.Core.Interfaces;
using IronNet.Core.Pagination;
using MediatR;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Business.Features.Users.Rules;
using TestAPI.Entity;
using TestAPI.Business.Features.UserSettings.Queries;

namespace TestAPI.Business.Features.UserSettings.Queries.GetPaginateByUser;

public class GetPaginateUserSettingByUserHandler : IRequestHandler<GetPaginateUserSettingByUserQuery, PaginateResponse<GetPaginateUserSettingByUserQueryItemDto>>
{
    private readonly IMapper _mapper;
    private readonly UserBusinessRules _userBusinessRules;
    private readonly ICurrentUserService _currentUserService;
    private readonly IUserSettingRepository _userSettingRepository;

    public GetPaginateUserSettingByUserHandler(
        IMapper mapper,
        UserBusinessRules userBusinessRules,
        ICurrentUserService currentUserService,
        IUserSettingRepository userSettingRepository
    )
    {
        _mapper = mapper;
        _userBusinessRules = userBusinessRules;
        _currentUserService = currentUserService;
        _userSettingRepository = userSettingRepository;
    }

    public async Task<PaginateResponse<GetPaginateUserSettingByUserQueryItemDto>> Handle(GetPaginateUserSettingByUserQuery request, CancellationToken cancellationToken)
    {
        Guid.TryParse(_currentUserService.UserId, out var userId);
        
        // Fetch paginated settings filtered by the given user id.
        Paginate<UserSetting, Guid> userSettings = await _userSettingRepository.PaginateAsync(
            page: request.Page,
            size: request.Size,
            predicate: UserSettingQueryFields.Fields.Filter(request.Filter, x => x.UserId == userId),
            orderBy: UserSettingQueryFields.Fields.Sort(request.Sort) ?? (x => x.OrderByDescending(x => x.CreatedAt)),
            cancellationToken: cancellationToken);

        // Map the paginated result to the response DTO.
        return _mapper.Map<PaginateResponse<GetPaginateUserSettingByUserQueryItemDto>>(userSettings);
    }
}