using AutoMapper;
using IronNet.Core.Pagination;
using TestAPI.Business.Features.Roles.Commands.Create;
using TestAPI.Business.Features.Roles.Commands.Delete;
using TestAPI.Business.Features.Roles.Commands.Restore;
using TestAPI.Business.Features.Roles.Commands.Update;
using TestAPI.Business.Features.Roles.Queries.GetLookup;
using TestAPI.Business.Features.Roles.Queries.GetPaginate;
using TestAPI.Entity;

namespace TestAPI.Business.Features.Roles.Mappings;

public class RoleProfile : Profile
{
    public RoleProfile()
    {
        // CreateRoleCommand → Role entity
        CreateMap<CreateRoleCommand, Role>();

        // Role entity → CreateRoleResponse
        CreateMap<Role, CreateRoleResponse>();

        // Role entity → UpdateRoleResponse
        CreateMap<Role, UpdateRoleResponse>();

        // Role entity → DeleteRoleResponse
        CreateMap<Role, DeleteRoleResponse>();

        // Role entity → RestoreRoleResponse
        CreateMap<Role, RestoreRoleResponse>();

        // Role entity → GetPaginateRoleQueryItemDto
        CreateMap<Role, GetPaginateRoleQueryItemDto>();
        CreateMap<Paginate<Role, Guid>, PaginateResponse<GetPaginateRoleQueryItemDto>>();

        // Role entity → GetLookupRoleQueryItemDto
        CreateMap<Role, GetLookupRoleQueryItemDto>();
    }
}