using AutoMapper;
using IronNet.Core.Pagination;
using TestAPI.Business.Features.UserSettings.Commands.Create;
using TestAPI.Business.Features.UserSettings.Commands.Delete;
using TestAPI.Business.Features.UserSettings.Queries.GetPaginate;
using TestAPI.Business.Features.UserSettings.Queries.GetPaginateByUser;
using TestAPI.Entity;

namespace TestAPI.Business.Features.UserSettings.Mappings;

public class UserSettingProfile : Profile
{
    public UserSettingProfile()
    {
        // CreateUserSettingCommand → UserSetting entity
        CreateMap<CreateUserSettingCommand, UserSetting>();

        // UserSetting entity → CreateUserSettingResponse
        CreateMap<UserSetting, CreateUserSettingResponse>();

        // UserSetting entity → DeleteUserSettingResponse
        CreateMap<UserSetting, DeleteUserSettingResponse>();

        // UserSetting entity → GetPaginateUserSettingQueryItemDto
        CreateMap<UserSetting, GetPaginateUserSettingQueryItemDto>();
        CreateMap<Paginate<UserSetting, Guid>, PaginateResponse<GetPaginateUserSettingQueryItemDto>>();
        
        // UserSetting entity → GetPaginateUserSettingByUserQueryItemDto
        CreateMap<UserSetting, GetPaginateUserSettingByUserQueryItemDto>();
        CreateMap<Paginate<UserSetting, Guid>, PaginateResponse<GetPaginateUserSettingByUserQueryItemDto>>();
    }
}