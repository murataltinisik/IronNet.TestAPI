using IronNet.Core.Interfaces;
using MediatR;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Business.DataAccess.Services.Abstractions;
using TestAPI.Business.Features.Users.Exceptions;
using TestAPI.Business.Features.Users.Rules;
using TestAPI.Business.Features.VerificationCodes.Exceptions;
using TestAPI.Entity;
using TestAPI.Entity.Enums;

namespace TestAPI.Business.Features.Users.Commands.ConfirmEmailChange;

public class ConfirmEmailChangeHandler : IRequestHandler<ConfirmEmailChangeCommand, ConfirmEmailChangeResponse>
{
    private readonly IUserRepository _userRepository;
    private readonly IVerificationCodeService _verificationCodeService;
    private readonly ICurrentUserService _currentUserService;
    private readonly ILocalizationService _localizationService;
    private readonly UserBusinessRules _userBusinessRules;

    public ConfirmEmailChangeHandler(
        IUserRepository userRepository,
        IVerificationCodeService verificationCodeService,
        ICurrentUserService currentUserService,
        ILocalizationService localizationService,
        UserBusinessRules userBusinessRules)
    {
        _userRepository = userRepository;
        _verificationCodeService = verificationCodeService;
        _currentUserService = currentUserService;
        _localizationService = localizationService;
        _userBusinessRules = userBusinessRules;
    }

    public async Task<ConfirmEmailChangeResponse> Handle(ConfirmEmailChangeCommand request, CancellationToken cancellationToken)
    {
        // Get the authenticated user's ID from the current session.
        Guid.TryParse(_currentUserService.UserId, out var userId);

        // Fetch the user and validate their account state.
        User user = await _userBusinessRules.MustBeByIdAsync(userId, cancellationToken: cancellationToken);
        _userBusinessRules.MustBeActive(user);
        _userBusinessRules.MustNotBeLocked(user);

        // Validate the email change verification code.
        bool isValid = await _verificationCodeService.ValidateAsync(userId, request.Code, VerificationCodeType.EmailChange, cancellationToken);
        if (!isValid)
            throw new InvalidVerificationCodeException(_localizationService.Translate("Exceptions.Auth.InvalidVerificationCode"));

        // Re-check that the new email is still not taken before applying the change.
        await _userBusinessRules.CannotBeDuplicateEmailAsync(request.NewEmail, cancellationToken: cancellationToken);

        // Consume the verification code so it cannot be reused.
        await _verificationCodeService.ConsumeAsync(userId, request.Code, VerificationCodeType.EmailChange, cancellationToken);

        // Apply the new email and reset email confirmation status.
        user.Email = request.NewEmail;
        user.IsEmailConfirmed = false;
        await _userRepository.UpdateAsync(user, cancellationToken);

        // Return a localized confirmation message with the new email.
        return new ConfirmEmailChangeResponse
        {
            Message = _localizationService.Translate("Responses.Auth.User.ConfirmEmailChange.Success"),
            NewEmail = request.NewEmail
        };
    }
}