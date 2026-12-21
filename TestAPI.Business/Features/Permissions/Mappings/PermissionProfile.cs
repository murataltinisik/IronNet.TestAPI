using AutoMapper;
using IronNet.Core.Pagination;
using TestAPI.Business.Features.Permissions.Commands.Create;
using TestAPI.Business.Features.Permissions.Commands.Delete;
using TestAPI.Business.Features.Permissions.Commands.Restore;
using TestAPI.Business.Features.Permissions.Commands.Update;
using TestAPI.Business.Features.Permissions.Queries.GetLookup;
using TestAPI.Business.Features.Permissions.Queries.GetPaginate;
using TestAPI.Entity;

namespace TestAPI.Business.Features.Permissions.Mappings;

public class PermissionProfile : Profile
{
    public PermissionProfile()
    {
        // CreatePermissionCommand → Permission entity
        CreateMap<CreatePermissionCommand, Permission>();

        // Permission entity → CreatePermissionResponse
        CreateMap<Permission, CreatePermissionResponse>();

        // Permission entity → UpdatePermissionResponse
        CreateMap<Permission, UpdatePermissionResponse>();

        // Permission entity → DeletePermissionResponse
        CreateMap<Permission, DeletePermissionResponse>();

        // Permission entity → RestorePermissionResponse
        CreateMap<Permission, RestorePermissionResponse>();

        // Permission entity → GetPaginatePermissionQueryItemDto
        CreateMap<Permission, GetPaginatePermissionQueryItemDto>();
        CreateMap<Paginate<Permission, Guid>, PaginateResponse<GetPaginatePermissionQueryItemDto>>();

        // Permission entity → GetLookupPermissionQueryItemDto
        CreateMap<Permission, GetLookupPermissionQueryItemDto>();
    }
}