using AutoMapper;
using IronNet.Core.Interfaces;
using MediatR;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Business.Features.UserSettings.Rules;
using TestAPI.Entity;

namespace TestAPI.Business.Features.UserSettings.Commands.Create;

public class CreateUserSettingHandler : IRequestHandler<CreateUserSettingCommand, CreateUserSettingResponse>
{
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;
    private readonly IUserSettingRepository _userSettingRepository;
    private readonly UserSettingBusinessRules _userSettingBusinessRules;

    public CreateUserSettingHandler(
        IMapper mapper,
        ICurrentUserService currentUserService,
        IUserSettingRepository userSettingRepository,
        UserSettingBusinessRules userSettingBusinessRules)
    {
        _mapper = mapper;
        _currentUserService = currentUserService;
        _userSettingRepository = userSettingRepository;
        _userSettingBusinessRules = userSettingBusinessRules;
    }

    public async Task<CreateUserSettingResponse> Handle(CreateUserSettingCommand request, CancellationToken cancellationToken)
    {
        // User Id
        Guid.TryParse(_currentUserService.UserId, out var userId);
        
        // Ensure the user does not already have a setting with the same key.
        await _userSettingBusinessRules.CannotHaveDuplicateKeyAsync(userId, request.Key, request.Value, cancellationToken: cancellationToken);

        // Map the command to the entity and persist it.
        UserSetting userSetting = _mapper.Map<UserSetting>(request);
        userSetting.UserId = userId;
        await _userSettingRepository.AddAsync(userSetting, cancellationToken);

        // Return the mapped response DTO.
        return _mapper.Map<CreateUserSettingResponse>(userSetting);
    }
}