using AutoMapper;
using IronNet.Core.Interfaces;
using MediatR;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Business.Features.UserSettings.Rules;
using TestAPI.Entity;

namespace TestAPI.Business.Features.UserSettings.Commands.Delete;

public class DeleteUserSettingHandler : IRequestHandler<DeleteUserSettingCommand, DeleteUserSettingResponse>
{
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;
    private readonly IUserSettingRepository _userSettingRepository;
    private readonly UserSettingBusinessRules _userSettingBusinessRules;

    public DeleteUserSettingHandler(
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

    public async Task<DeleteUserSettingResponse> Handle(DeleteUserSettingCommand request, CancellationToken cancellationToken)
    {
        // Ensure the setting exists before attempting deletion.
        UserSetting userSetting = await _userSettingBusinessRules.MustExistByIdAsync(request.Id, cancellationToken);

        // Ensure the requesting user is the owner of the setting.
        Guid.TryParse(_currentUserService.UserId, out var userId);
        _userSettingBusinessRules.MustBeOwner(userSetting, userId);

        // Soft-delete the setting.
        await _userSettingRepository.DeleteAsync(userSetting, isPermanent: true, cancellationToken: cancellationToken);

        // Return the deleted setting's id.
        return _mapper.Map<DeleteUserSettingResponse>(userSetting);
    }
}