using AutoMapper;
using IronNet.Core.Pagination;
using TestAPI.Business.Features.MetaDataKeys.Commands.Create;
using TestAPI.Business.Features.MetaDataKeys.Commands.Delete;
using TestAPI.Business.Features.MetaDataKeys.Commands.Restore;
using TestAPI.Business.Features.MetaDataKeys.Commands.Update;
using TestAPI.Business.Features.MetaDataKeys.Queries.GetLookup;
using TestAPI.Business.Features.MetaDataKeys.Queries.GetPaginate;
using TestAPI.Entity;

namespace TestAPI.Business.Features.MetaDataKeys.Mappings;

public class MetaDataKeyProfile : Profile
{
    public MetaDataKeyProfile()
    {
        // CreateMetaDataKeyCommand → MetaDataKey entity
        CreateMap<CreateMetaDataKeyCommand, MetaDataKey>();

        // MetaDataKey entity → CreateMetaDataKeyResponse
        CreateMap<MetaDataKey, CreateMetaDataKeyResponse>();

        // MetaDataKey entity → UpdateMetaDataKeyResponse
        CreateMap<MetaDataKey, UpdateMetaDataKeyResponse>();

        // MetaDataKey entity → DeleteMetaDataKeyResponse
        CreateMap<MetaDataKey, DeleteMetaDataKeyResponse>();

        // MetaDataKey entity → RestoreMetaDataKeyResponse
        CreateMap<MetaDataKey, RestoreMetaDataKeyResponse>();

        // MetaDataKey entity → GetPaginateMetaDataKeyQueryItemDto
        CreateMap<MetaDataKey, GetPaginateMetaDataKeyQueryItemDto>();
        CreateMap<Paginate<MetaDataKey, Guid>, PaginateResponse<GetPaginateMetaDataKeyQueryItemDto>>();

        // MetaDataKey entity → GetLookupMetaDataKeyQueryItemDto
        CreateMap<MetaDataKey, GetLookupMetaDataKeyQueryItemDto>();
    }
}