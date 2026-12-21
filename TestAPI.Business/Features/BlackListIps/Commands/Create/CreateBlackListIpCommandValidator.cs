using FluentValidation;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.BlackListIps.Commands.Create;

public class CreateBlackListIpCommandValidator : AbstractValidator<CreateBlackListIpCommand>
{
    public CreateBlackListIpCommandValidator(ILocalizationService localizationService)
    {
        // IP address is required and must be a valid IPv4 or IPv6 format.
        RuleFor(x => x.IpAddress)
            .NotEmpty()
            .WithMessage(localizationService.Translate("Validations.BlackListIp.IpAddress.Required"))
            .Matches(@"^(\d{1,3}\.){3}\d{1,3}$|^([0-9a-fA-F]{0,4}:){2,7}[0-9a-fA-F]{0,4}$")
            .WithMessage(localizationService.Translate("Validations.BlackListIp.IpAddress.Invalid"));

        // Reason must not exceed 500 characters if provided.
        RuleFor(x => x.Reason)
            .MaximumLength(500)
            .WithMessage(localizationService.Translate("Validations.BlackListIp.Reason.MaxLength"))
            .When(x => x.Reason is not null);

        // Expiration date must be in the future if provided.
        RuleFor(x => x.ExpiresAt)
            .GreaterThan(DateTime.UtcNow)
            .WithMessage(localizationService.Translate("Validations.BlackListIp.ExpiresAt.MustBeFuture"))
            .When(x => x.ExpiresAt is not null);
    }
}