using IronNet.Core.Interfaces;
using IronNet.Core.Mail;
using MediatR;
using TestAPI.Business.DataAccess.Repositories.Interfaces;
using TestAPI.Business.DataAccess.Services.Abstractions;
using TestAPI.Business.Features.Users.Rules;
using TestAPI.Entity;
using TestAPI.Entity.Enums;

namespace TestAPI.Business.Features.ApiKeys.Commands.SendApiKeyCode;

// Handles sending a verification code to the authenticated user's email for API key access.
public class SendApiKeyCodeHandler : IRequestHandler<SendApiKeyCodeCommand, SendApiKeyCodeResponse>
{
    private readonly IUserRepository _userRepository;
    private readonly IVerificationCodeService _verificationCodeService;
    private readonly ICurrentUserService _currentUserService;
    private readonly IMailService _mailService;
    private readonly ILocalizationService _localizationService;
    private readonly UserBusinessRules _userBusinessRules;

    // Initializes the handler with required dependencies.
    public SendApiKeyCodeHandler(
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

    // Generates a verification code and sends it to the authenticated user's email.
    public async Task<SendApiKeyCodeResponse> Handle(SendApiKeyCodeCommand request, CancellationToken cancellationToken)
    {
        // Get the authenticated user's ID from the current session.
        Guid.TryParse(_currentUserService.UserId, out var userId);

        // Fetch the user and validate their account state.
        User user = await _userBusinessRules.MustBeByIdAsync(userId, cancellationToken: cancellationToken);
        _userBusinessRules.MustBeActive(user);
        _userBusinessRules.MustNotBeLocked(user);

        // Generate a new verification code for API key access.
        string code = await _verificationCodeService.GenerateAsync(userId, 8, VerificationCodeType.ApiKeyAccess, cancellationToken);

        // Send the verification code to the user's email.
        SmtpMailMessage mailMessage = new()
        {
            IsHtml = true,
            To = [user.Email],
            Subject = _localizationService.Translate("Responses.ApiKey.SendCode.Subject"),
            Body = string.Format(_localizationService.Translate("Responses.ApiKey.SendCode.Body"), code),
        };
        await _mailService.SendAsync(mailMessage, cancellationToken);

        // Return a localized confirmation message.
        return new SendApiKeyCodeResponse
        {
            Message = _localizationService.Translate("Responses.ApiKey.SendCode.Sent")
        };
    }
}