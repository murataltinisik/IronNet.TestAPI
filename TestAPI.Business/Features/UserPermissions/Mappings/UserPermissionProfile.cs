using AutoMapper;
using TestAPI.Business.Features.UserPermissions.Commands.Create;
using TestAPI.Business.Features.UserPermissions.Commands.Delete;
using TestAPI.Entity;

namespace TestAPI.Business.Features.UserPermissions.Mappings;

public class UserPermissionProfile : Profile
{
    public UserPermissionProfile()
    {
        // CreateUserPermissionCommand → UserPermission entity
        CreateMap<CreateUserPermissionCommand, UserPermission>();

        // UserPermission entity → CreateUserPermissionResponse
        CreateMap<UserPermission, CreateUserPermissionResponse>();

        // UserPermission entity → DeleteUserPermissionResponse
        CreateMap<UserPermission, DeleteUserPermissionResponse>();
    }   
}