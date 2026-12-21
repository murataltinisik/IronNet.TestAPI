using AutoMapper;
using TestAPI.Business.Features.UserRoles.Commands.Create;
using TestAPI.Business.Features.UserRoles.Commands.Delete;
using TestAPI.Entity;

namespace TestAPI.Business.Features.UserRoles.Mappings;

public class UserRoleProfile : Profile
{
    public UserRoleProfile()
    {
        // CreateUserRoleCommand → UserRole entity
        CreateMap<CreateUserRoleCommand, UserRole>();

        // UserRole entity → CreateUserRoleResponse
        CreateMap<UserRole, CreateUserRoleResponse>();

        // UserRole entity → DeleteUserRoleResponse
        CreateMap<UserRole, DeleteUserRoleResponse>();
    }   
}