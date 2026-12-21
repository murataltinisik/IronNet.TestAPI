using AutoMapper;
using IronNet.Core.Interfaces;
using MediatR;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Business.Features.UserMetaDatas.Rules;
using TestAPI.Entity;

namespace TestAPI.Business.Features.UserMetaDatas.Commands.Delete;

public class DeleteUserMetaDataHandler : IRequestHandler<DeleteUserMetaDataCommand, DeleteUserMetaDataResponse>
{
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;
    private readonly IUserMetaDataRepository _userMetaDataRepository;
    private readonly UserMetaDataBusinessRules _userMetaDataBusinessRules;

    public DeleteUserMetaDataHandler(
        IMapper mapper,
        ICurrentUserService currentUserService,
        IUserMetaDataRepository userMetaDataRepository,
        UserMetaDataBusinessRules userMetaDataBusinessRules)
    {
        _mapper = mapper;
        _currentUserService = currentUserService;
        _userMetaDataRepository = userMetaDataRepository;
        _userMetaDataBusinessRules = userMetaDataBusinessRules;
    }

    public async Task<DeleteUserMetaDataResponse> Handle(DeleteUserMetaDataCommand request, CancellationToken cancellationToken)
    {
        // Ensure the metadata entry exists before attempting deletion.
        UserMetaData userMetaData = await _userMetaDataBusinessRules.MustExistByIdAsync(request.Id, cancellationToken);

        // Soft-delete the metadata entry.
        await _userMetaDataRepository.DeleteAsync(userMetaData, isPermanent: true, cancellationToken: cancellationToken);

        // Return the deleted metadata entry's id.
        return _mapper.Map<DeleteUserMetaDataResponse>(userMetaData);
    }
}