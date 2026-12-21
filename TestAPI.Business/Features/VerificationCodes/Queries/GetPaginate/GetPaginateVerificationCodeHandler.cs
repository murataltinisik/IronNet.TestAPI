using AutoMapper;
using IronNet.Core.Pagination;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Entity;
using TestAPI.Business.Features.VerificationCodes.Queries;

namespace TestAPI.Business.Features.VerificationCodes.Queries.GetPaginate;

public class GetPaginateVerificationCodeHandler : IRequestHandler<GetPaginateVerificationCodeQuery, PaginateResponse<GetPaginateVerificationCodeQueryItemDto>>
{
    private readonly IMapper _mapper;
    private readonly IVerificationCodeRepository _verificationCodeRepository;
    
    public GetPaginateVerificationCodeHandler(IMapper mapper, IVerificationCodeRepository verificationCodeRepository)
    {
        _mapper = mapper;
        _verificationCodeRepository = verificationCodeRepository;
    }

    public async Task<PaginateResponse<GetPaginateVerificationCodeQueryItemDto>> Handle(GetPaginateVerificationCodeQuery request, CancellationToken cancellationToken)
    {
        // Fetch the requested page of verification code records from the data store.
        Paginate<VerificationCode, Guid> dataSource = await _verificationCodeRepository.PaginateAsync(
            page: request.Page,
            size: request.Size,
            predicate: VerificationCodeQueryFields.Fields.Filter(request.Filter),
            orderBy: VerificationCodeQueryFields.Fields.Sort(request.Sort) ?? (source => source.OrderByDescending(x => x.CreatedAt)),
            include: source => source.Include(x => x.User),
            cancellationToken: cancellationToken
        );

        // Project the paginated entity result into the DTO envelope and return.
        return _mapper.Map<PaginateResponse<GetPaginateVerificationCodeQueryItemDto>>(dataSource);
    }
}