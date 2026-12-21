using AutoMapper;
using IronNet.Core.Pagination;
using TestAPI.Business.Features.Backups.Commands.Create;
using TestAPI.Business.Features.Backups.Queries.GetPaginate;
using TestAPI.Entity;

namespace TestAPI.Business.Features.Backups.Mappings;

public class BackupProfile : Profile
{
    public BackupProfile()
    {
        CreateMap<Backup, CreateBackupCommand>().ReverseMap();
        CreateMap<Backup, CreateBackupResponse>().ReverseMap();
        
        CreateMap<Backup, GetPaginateBackupQueryItemDto>();
        CreateMap<Paginate<Backup, Guid>, PaginateResponse<GetPaginateBackupQueryItemDto>>();
    }
}