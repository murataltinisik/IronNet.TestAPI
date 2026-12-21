using AutoMapper;
using MediatR;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Business.Features.UserMetaDatas.Rules;
using TestAPI.Entity;

namespace TestAPI.Business.Features.UserMetaDatas.Commands.Create;

public class CreateUserMetaDataHandler : IRequestHandler<CreateUserMetaDataCommand, CreateUserMetaDataResponse>
{
    private readonly IMapper _mapper;
    private readonly IUserMetaDataRepository _userMetaDataRepository;
    private readonly UserMetaDataBusinessRules _userMetaDataBusinessRules;

    public CreateUserMetaDataHandler(
        IMapper mapper,
        IUserMetaDataRepository userMetaDataRepository,
        UserMetaDataBusinessRules userMetaDataBusinessRules)
    {
        _mapper = mapper;
        _userMetaDataRepository = userMetaDataRepository;
        _userMetaDataBusinessRules = userMetaDataBusinessRules;
    }

    public async Task<CreateUserMetaDataResponse> Handle(CreateUserMetaDataCommand request, CancellationToken cancellationToken)
    {
        // Ensure the user does not already have a metadata entry with the same key.
        await _userMetaDataBusinessRules.CannotHaveDuplicateKeyAsync(request.UserId, request.MetaDataKeyId, cancellationToken);

        // Map the command to the entity and persist it.
        UserMetaData userMetaData = _mapper.Map<UserMetaData>(request);
        await _userMetaDataRepository.AddAsync(userMetaData, cancellationToken);

        // Return the mapped response DTO.
        return _mapper.Map<CreateUserMetaDataResponse>(userMetaData);
    }
}