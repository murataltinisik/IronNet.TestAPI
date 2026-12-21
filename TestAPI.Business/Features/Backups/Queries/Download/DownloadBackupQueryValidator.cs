using FluentValidation;
using IronNet.Core.Interfaces;
using TestAPI.Business.Common.Validators;

namespace TestAPI.Business.Features.Backups.Queries.Download;

public class DownloadBackupQueryValidator : AbstractValidator<DownloadBackupQuery>
{
    public DownloadBackupQueryValidator(ILocalizationService localizationService)
    {
        Include(new GuidValidator<DownloadBackupQuery>(localizationService, x => x.Id, "Validations.Backup.Id.Required"));
    }
}