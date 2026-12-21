using IronNet.Core.Interfaces;
using MediatR;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Business.DataAccess.Services.Abstractions;
using TestAPI.Business.Features.Users.Rules;
using TestAPI.Business.Features.VerificationCodes.Exceptions;
using TestAPI.Business.Features.VerificationCodes.Rules;
using TestAPI.Entity;
using TestAPI.Entity.Enums;

namespace TestAPI.Business.Features.Auth.Commands.ResetPassword;

public class ResetPasswordHandler : IRequestHandler<ResetPasswordCommand, ResetPasswordResponse>
{
    private readonly IHashService _hashService;
    private readonly IUserRepository _userRepository;
    private readonly UserBusinessRules _userBusinessRules;
    private readonly ILocalizationService _localizationService;
    private readonly IVerificationCodeService _verificationCodeService;
    private readonly VerificationCodeBusinessRules _verificationCodeBusinessRules;

    public ResetPasswordHandler(
        IHashService hashService,
        UserBusinessRules userBusinessRules,
        IUserRepository userRepository,
        ILocalizationService localizationService,
        IVerificationCodeService verificationCodeService,
        VerificationCodeBusinessRules verificationCodeBusinessRules)
    {
        _hashService = hashService;
        _userBusinessRules = userBusinessRules;
        _userRepository = userRepository;
        _localizationService = localizationService;
        _verificationCodeService = verificationCodeService;
        _verificationCodeBusinessRules = verificationCodeBusinessRules;
    }

    public async Task<ResetPasswordResponse> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
    {
        // Retrieve the user by email address, throwing if not found.
        User user = await _userBusinessRules.MustBeByEmailAsync(request.Email, cancellationToken);

        // Ensure the account is active and not locked before proceeding.
        _userBusinessRules.MustBeActive(user);
        _userBusinessRules.MustNotBeLocked(user);

        // Validate the one-time code issued during the forgot-password step.
        await _verificationCodeBusinessRules.MustBeValidAsync(user.Id, request.Code, VerificationCodeType.ForgotPassword, cancellationToken);

        // Mark the code as consumed so it cannot be reused.
        await _verificationCodeService.ConsumeAsync(user.Id, request.Code, VerificationCodeType.ForgotPassword, cancellationToken);

        // Hash the new password and persist it.
        user.Password = _hashService.Hash(request.NewPassword);
        await _userRepository.UpdateAsync(user, cancellationToken);

        return new ResetPasswordResponse
        {
            Message = _localizationService.Translate("Responses.Auth.ResetPassword.Success")
        };
    }
}