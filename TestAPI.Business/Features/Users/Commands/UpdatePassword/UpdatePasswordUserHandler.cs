using IronNet.Core.Interfaces;
using MediatR;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Business.Features.Users.Rules;
using TestAPI.Entity;

namespace TestAPI.Business.Features.Users.Commands.UpdatePassword;

public class UpdatePasswordUserHandler : IRequestHandler<UpdatePasswordUserCommand, UpdatePasswordUserResponse>
{
    private readonly IUserRepository _userRepository;
    private readonly UserBusinessRules _userBusinessRules;
    private readonly IHashService _hashService;
    private readonly ILocalizationService _localizationService;

    public UpdatePasswordUserHandler(
        IUserRepository userRepository,
        UserBusinessRules userBusinessRules,
        IHashService hashService,
        ILocalizationService localizationService)
    {
        _userRepository = userRepository;
        _userBusinessRules = userBusinessRules;
        _hashService = hashService;
        _localizationService = localizationService;
    }

    public async Task<UpdatePasswordUserResponse> Handle(UpdatePasswordUserCommand request, CancellationToken cancellationToken)
    {
        // Ensure the user record exists.
        User user = await _userBusinessRules.MustBeByIdAsync(request.Id, cancellationToken: cancellationToken);

        // Hash and apply the new password.
        user.Password = _hashService.Hash(request.NewPassword);
        await _userRepository.UpdateAsync(user, cancellationToken);

        // Return a localized confirmation message.
        return new UpdatePasswordUserResponse
        {
            Message = _localizationService.Translate("Responses.Auth.User.UpdatePassword.Success")
        };
    }
}