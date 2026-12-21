using AutoMapper;
using IronNet.Core.Pagination;
using TestAPI.Business.Features.VerificationCodes.Queries.GetPaginate;
using TestAPI.Business.Features.VerificationCodes.Queries.GetPaginateByUser;
using TestAPI.Entity;

namespace TestAPI.Business.Features.VerificationCodes.Mappings;

public class VerificationCodeProfile : Profile
{
    public VerificationCodeProfile()
    {
        CreateMap<VerificationCode, GetPaginateVerificationCodeQueryItemDto>();
        CreateMap<Paginate<VerificationCode, Guid>, PaginateResponse<GetPaginateVerificationCodeQueryItemDto>>();
        
        CreateMap<VerificationCode, GetPaginateByUserVerificationCodeQueryItemDto>();
        CreateMap<Paginate<VerificationCode, Guid>, PaginateResponse<GetPaginateByUserVerificationCodeQueryItemDto>>();
    }
}