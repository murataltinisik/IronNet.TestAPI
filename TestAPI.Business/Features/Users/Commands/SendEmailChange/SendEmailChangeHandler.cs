using IronNet.Core.Interfaces;
using IronNet.Core.Mail;
using MediatR;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Business.DataAccess.Services.Abstractions;
using TestAPI.Business.Features.Users.Rules;
using TestAPI.Entity;
using TestAPI.Entity.Enums;

namespace TestAPI.Business.Features.Users.Commands.SendEmailChange;

public class SendEmailChangeHandler : IRequestHandler<SendEmailChangeCommand, SendEmailChangeResponse>
{
    private readonly IVerificationCodeService _verificationCodeService;
    private readonly ICurrentUserService _currentUserService;
    private readonly IMailService _mailService;
    private readonly ILocalizationService _localizationService;
    private readonly UserBusinessRules _userBusinessRules;

    public SendEmailChangeHandler(
        IVerificationCodeService verificationCodeService,
        ICurrentUserService currentUserService,
        IMailService mailService,
        ILocalizationService localizationService,
        UserBusinessRules userBusinessRules)
    {
        _verificationCodeService = verificationCodeService;
        _currentUserService = currentUserService;
        _mailService = mailService;
        _localizationService = localizationService;
        _userBusinessRules = userBusinessRules;
    }

    public async Task<SendEmailChangeResponse> Handle(SendEmailChangeCommand request, CancellationToken cancellationToken)
    {
        // Get the authenticated user's ID from the current session.
        Guid.TryParse(_currentUserService.UserId, out var userId);

        // Fetch the user and validate their account state.
        User user = await _userBusinessRules.MustBeByIdAsync(userId, cancellationToken: cancellationToken);
        _userBusinessRules.MustBeActive(user);
        _userBusinessRules.MustNotBeLocked(user);

        // Ensure the new email is not already in use by another account.
        await _userBusinessRules.CannotBeDuplicateEmailAsync(request.NewEmail, cancellationToken: cancellationToken);

        // Generate a verification code for the email change flow.
        string code = await _verificationCodeService.GenerateAsync(userId, 8, VerificationCodeType.EmailChange, cancellationToken);

        // Send the verification code to the new email address.
        SmtpMailMessage mailMessage = new()
        {
            IsHtml = true,
            To = [request.NewEmail],
            Subject = _localizationService.Translate("Responses.Auth.User.SendEmailChange.Subject"),
            Body = string.Format(_localizationService.Translate("Responses.Auth.User.SendEmailChange.Body"), code),
        };
        await _mailService.SendAsync(mailMessage, cancellationToken);

        // Return a localized confirmation message.
        return new SendEmailChangeResponse
        {
            Message = _localizationService.Translate("Responses.Auth.User.SendEmailChange.Sent")
        };
    }
}