using FluentValidation;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.SystemControl.Commands.EnableMaintenance;

public class EnableMaintenanceCommandValidator : AbstractValidator<EnableMaintenanceCommand>
{
    public EnableMaintenanceCommandValidator(ILocalizationService localizationService)
    {
        RuleFor(x => x.Message)
            .MaximumLength(500)
            .WithMessage(localizationService.Translate("Validations.System.EnableMaintenance.Message.MaxLength"));

        RuleFor(x => x.Reason)
            .MaximumLength(100)
            .WithMessage(localizationService.Translate("Validations.System.EnableMaintenance.Reason.MaxLength"));

        RuleFor(x => x.ScheduledDownTime)
            .GreaterThan(DateTime.UtcNow)
            .WithMessage(localizationService.Translate("Validations.System.EnableMaintenance.ScheduledDownTime.MustBeFuture"))
            .When(x => x.ScheduledDownTime.HasValue);
    }
}