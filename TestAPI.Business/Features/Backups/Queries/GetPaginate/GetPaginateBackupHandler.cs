using AutoMapper;
using IronNet.Core.Pagination;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Entity;
using TestAPI.Business.Features.Backups.Queries;

namespace TestAPI.Business.Features.Backups.Queries.GetPaginate;

public class GetPaginateBackupHandler : IRequestHandler<GetPaginateBackupQuery, PaginateResponse<GetPaginateBackupQueryItemDto>>
{
    private readonly IMapper _mapper;
    private readonly IBackupRepository _backupRepository;

    public GetPaginateBackupHandler(IMapper mapper, IBackupRepository backupRepository)
    {
        _mapper = mapper;
        _backupRepository = backupRepository;
    }

    public async Task<PaginateResponse<GetPaginateBackupQueryItemDto>> Handle(GetPaginateBackupQuery request, CancellationToken cancellationToken)
    {
        // Retrieve a paginated list of backups, including the user who created each one.
        // Soft-deleted backups are excluded automatically by the global query filter.
        // Results are sorted newest first so the most recent backup appears at the top.
        Paginate<Backup, Guid> dataSource =
            await _backupRepository.PaginateAsync(
                page: request.Page,
                size: request.Size,
                predicate: BackupQueryFields.Fields.Filter(request.Filter),
                include: source => source.Include(x => x.CreatedUser),
                orderBy: BackupQueryFields.Fields.Sort(request.Sort) ?? (source => source.OrderByDescending(x => x.CreatedAt)),
                cancellationToken: cancellationToken
            );

        // Map the paginated entities to the response DTO, keeping the pagination metadata.
        return _mapper.Map<PaginateResponse<GetPaginateBackupQueryItemDto>>(dataSource);
    }
}