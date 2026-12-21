using AutoMapper;
using IronNet.Core.Pagination;
using TestAPI.Business.Features.UserMetaDatas.Commands.Create;
using TestAPI.Business.Features.UserMetaDatas.Commands.Delete;
using TestAPI.Business.Features.UserMetaDatas.Queries.GetPaginateByUser;
using TestAPI.Entity;

namespace TestAPI.Business.Features.UserMetaDatas.Mappings;

public class UserMetaDataProfile : Profile
{
    public UserMetaDataProfile()
    {
        // CreateUserMetaDataCommand → UserMetaData entity
        CreateMap<CreateUserMetaDataCommand, UserMetaData>();

        // UserMetaData entity → CreateUserMetaDataResponse
        CreateMap<UserMetaData, CreateUserMetaDataResponse>();

        // UserMetaData entity → DeleteUserMetaDataResponse
        CreateMap<UserMetaData, DeleteUserMetaDataResponse>();

        // UserMetaData entity → GetPaginateUserMetaDataByUserQueryItemDto
        CreateMap<UserMetaData, GetPaginateUserMetaDataByUserQueryItemDto>();
        CreateMap<Paginate<UserMetaData, Guid>, PaginateResponse<GetPaginateUserMetaDataByUserQueryItemDto>>();
    }
}