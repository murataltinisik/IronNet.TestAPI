using IronNet.Core.Interfaces;
using IronNet.Core.Mail;
using MediatR;
using TestAPI.Business.DataAccess.Services.Abstractions;
using TestAPI.Business.Features.Users.Rules;
using TestAPI.Entity;
using TestAPI.Entity.Enums;

namespace TestAPI.Business.Features.Auth.Commands.ForgotPassword;

public class ForgotPasswordHandler : IRequestHandler<ForgotPasswordCommand, ForgotPasswordResponse>
{
    private readonly IMailService _mailService;
    private readonly UserBusinessRules _userBusinessRules;
    private readonly ILocalizationService _localizationService;
    private readonly IVerificationCodeService _verificationCodeService;

    public ForgotPasswordHandler(
        IMailService mailService,
        UserBusinessRules userBusinessRules,
        ILocalizationService localizationService,
        IVerificationCodeService verificationCodeService
    )
    {
        _mailService = mailService;
        _userBusinessRules = userBusinessRules;
        _localizationService = localizationService;
        _verificationCodeService = verificationCodeService;
    }

    public async Task<ForgotPasswordResponse> Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
    {
        // Retrieve the user by email address, throwing if not found.
        User user = await _userBusinessRules.MustBeByEmailAsync(request.Email, cancellationToken);

        // Ensure the account is active and not locked before proceeding.
        _userBusinessRules.MustBeActive(user);
        _userBusinessRules.MustNotBeLocked(user);

        // Generate a one-time verification code and persist it.
        // Any previously active codes of the same type are invalidated automatically.
        string code = await _verificationCodeService.GenerateAsync(user.Id, 8, VerificationCodeType.ForgotPassword, cancellationToken);

        // Build the password reset email with the generated code embedded in the body.
        SmtpMailMessage mailMessage = new()
        {
            IsHtml = true,
            To = [user.Email],
            Body = string.Format(_localizationService.Translate("Responses.Auth.ForgotPassword.Body"), code),
            Subject = _localizationService.Translate("Responses.Auth.ForgotPassword.Subject"),
        };

        // Dispatch the email to the user's registered address.
        await _mailService.SendAsync(mailMessage, cancellationToken);

        return new ForgotPasswordResponse
        {
            Message = _localizationService.Translate("Responses.Auth.ForgotPassword.Sent")
        };
    }
}
