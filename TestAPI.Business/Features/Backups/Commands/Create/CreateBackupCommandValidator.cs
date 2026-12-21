using FluentValidation;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Features.Backups.Commands.Create;

public class CreateBackupCommandValidator : AbstractValidator<CreateBackupCommand>
{
    public CreateBackupCommandValidator(ILocalizationService localizationService)
    {
        RuleFor(x => x.FileName)
            .MaximumLength(100)
            .WithMessage(localizationService.Translate("Validations.Backup.FileName.MaxLength"))
            .Matches("^[A-Za-z0-9_-]+$")
            .WithMessage(localizationService.Translate("Validations.Backup.FileName.Invalid"))
            .When(x => !string.IsNullOrWhiteSpace(x.FileName));
    }
}