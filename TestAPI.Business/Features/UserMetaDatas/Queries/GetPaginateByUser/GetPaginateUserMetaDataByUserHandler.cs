using AutoMapper;
using IronNet.Core.Pagination;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Business.Features.Users.Rules;
using TestAPI.Entity;
using TestAPI.Business.Features.UserMetaDatas.Queries;

namespace TestAPI.Business.Features.UserMetaDatas.Queries.GetPaginateByUser;

public class GetPaginateUserMetaDataByUserHandler : IRequestHandler<GetPaginateUserMetaDataByUserQuery, PaginateResponse<GetPaginateUserMetaDataByUserQueryItemDto>>
{
    private readonly IMapper _mapper;
    private readonly IUserMetaDataRepository _userMetaDataRepository;
    private readonly UserBusinessRules _userBusinessRules;

    public GetPaginateUserMetaDataByUserHandler(
        IMapper mapper,
        IUserMetaDataRepository userMetaDataRepository,
        UserBusinessRules userBusinessRules)
    {
        _mapper = mapper;
        _userMetaDataRepository = userMetaDataRepository;
        _userBusinessRules = userBusinessRules;
    }

    public async Task<PaginateResponse<GetPaginateUserMetaDataByUserQueryItemDto>> Handle(GetPaginateUserMetaDataByUserQuery request, CancellationToken cancellationToken)
    {
        // Ensure the user exists before querying their metadata.
        await _userBusinessRules.MustBeByIdAsync(request.UserId, cancellationToken: cancellationToken);

        // Fetch paginated metadata entries filtered by the given user id, including key details.
        Paginate<UserMetaData, Guid> userMetaDatas = await _userMetaDataRepository.PaginateAsync(
            page: request.Page,
            size: request.Size,
            predicate: UserMetaDataQueryFields.Fields.Filter(request.Filter, x => x.UserId == request.UserId),
            include: x => x.Include(x => x.MetaDataKey),
            orderBy: UserMetaDataQueryFields.Fields.Sort(request.Sort) ?? (x => x.OrderByDescending(x => x.CreatedAt)),
            cancellationToken: cancellationToken);

        // Map the paginated result to the response DTO.
        return _mapper.Map<PaginateResponse<GetPaginateUserMetaDataByUserQueryItemDto>>(userMetaDatas);
    }
}