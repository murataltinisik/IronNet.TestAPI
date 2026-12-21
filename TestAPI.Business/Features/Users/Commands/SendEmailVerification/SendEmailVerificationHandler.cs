using IronNet.Core.Interfaces;
using IronNet.Core.Mail;
using MediatR;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Business.DataAccess.Services.Abstractions;
using TestAPI.Business.Features.Users.Rules;
using TestAPI.Entity;
using TestAPI.Entity.Enums;

namespace TestAPI.Business.Features.Users.Commands.SendEmailVerification;

public class SendEmailVerificationHandler : IRequestHandler<SendEmailVerificationCommand, SendEmailVerificationResponse>
{
    private readonly IUserRepository _userRepository;
    private readonly IVerificationCodeService _verificationCodeService;
    private readonly ICurrentUserService _currentUserService;
    private readonly IMailService _mailService;
    private readonly ILocalizationService _localizationService;
    private readonly UserBusinessRules _userBusinessRules;

    public SendEmailVerificationHandler(
        IUserRepository userRepository,
        IVerificationCodeService verificationCodeService,
        ICurrentUserService currentUserService,
        IMailService mailService,
        ILocalizationService localizationService,
        UserBusinessRules userBusinessRules)
    {
        _userRepository = userRepository;
        _verificationCodeService = verificationCodeService;
        _currentUserService = currentUserService;
        _mailService = mailService;
        _localizationService = localizationService;
        _userBusinessRules = userBusinessRules;
    }

    public async Task<SendEmailVerificationResponse> Handle(SendEmailVerificationCommand request, CancellationToken cancellationToken)
    {
        // Get the authenticated user's ID from the current session.
        Guid.TryParse(_currentUserService.UserId, out var userId);

        // Fetch the user and validate their account state.
        User user = await _userBusinessRules.MustBeByIdAsync(userId, cancellationToken: cancellationToken);
        _userBusinessRules.MustBeActive(user);
        _userBusinessRules.MustNotBeLocked(user);

        // Generate a new email verification code.
        string code = await _verificationCodeService.GenerateAsync(userId, 8, VerificationCodeType.EmailVerification, cancellationToken);

        // Send the verification code to the user's current email address.
        SmtpMailMessage mailMessage = new()
        {
            IsHtml = true,
            To = [user.Email],
            Subject = _localizationService.Translate("Responses.Auth.User.SendEmailVerification.Subject"),
            Body = string.Format(_localizationService.Translate("Responses.Auth.User.SendEmailVerification.Body"), code),
        };
        await _mailService.SendAsync(mailMessage, cancellationToken);

        // Return a localized confirmation message.
        return new SendEmailVerificationResponse
        {
            Message = _localizationService.Translate("Responses.Auth.User.SendEmailVerification.Sent")
        };
    }
}