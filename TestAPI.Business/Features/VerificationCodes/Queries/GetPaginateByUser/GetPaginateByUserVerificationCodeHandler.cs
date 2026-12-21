using AutoMapper;
using IronNet.Core.Interfaces;
using IronNet.Core.Pagination;
using MediatR;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Business.Features.Users.Rules;
using TestAPI.Entity;
using TestAPI.Business.Features.VerificationCodes.Queries;

namespace TestAPI.Business.Features.VerificationCodes.Queries.GetPaginateByUser;

public class GetPaginateByUserVerificationCodeHandler : IRequestHandler<GetPaginateByUserVerificationCodeQuery, PaginateResponse<GetPaginateByUserVerificationCodeQueryItemDto>>
{
    private readonly IMapper _mapper;
    private readonly UserBusinessRules _userBusinessRules;
    private readonly ICurrentUserService _currentUserService;
    private readonly IVerificationCodeRepository _verificationCodeRepository;

    public GetPaginateByUserVerificationCodeHandler(IMapper mapper, UserBusinessRules userBusinessRules, ICurrentUserService currentUserService, IVerificationCodeRepository verificationCodeRepository)
    {
        _mapper = mapper;
        _userBusinessRules = userBusinessRules;
        _currentUserService = currentUserService;
        _verificationCodeRepository = verificationCodeRepository;
    }

    public async Task<PaginateResponse<GetPaginateByUserVerificationCodeQueryItemDto>> Handle(GetPaginateByUserVerificationCodeQuery request, CancellationToken cancellationToken)
    {
        // Resolve the target user: default to the authenticated user's own ID.
        Guid.TryParse(_currentUserService.UserId, out Guid userId);
        
        // Super admins may query any user's verification codes by passing an explicit UserId.
        if (_currentUserService.IsInRole("SUPER_ADMIN"))
            userId = request.UserId;
        
        // Ensure the resolved user exists before querying their verification codes.
        await _userBusinessRules.MustBeByIdAsync(userId, cancellationToken: cancellationToken);
        
        // Fetch the requested page of verification code records,
        // ordered by creation date descending so the most recent codes appear first.
        Paginate<VerificationCode, Guid> dataSource = await _verificationCodeRepository.PaginateAsync(
            page: request.Page,
            size: request.Size,
            predicate: VerificationCodeQueryFields.Fields.Filter(request.Filter, x => x.UserId == userId),
            orderBy: VerificationCodeQueryFields.Fields.Sort(request.Sort) ?? (source => source.OrderByDescending(x => x.CreatedAt)),
            cancellationToken: cancellationToken);

        // Project the paginated entity result into the DTO envelope and return.
        return _mapper.Map<PaginateResponse<GetPaginateByUserVerificationCodeQueryItemDto>>(dataSource);
    }
}