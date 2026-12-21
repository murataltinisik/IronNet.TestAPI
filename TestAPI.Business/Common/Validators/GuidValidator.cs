using System.Linq.Expressions;
using FluentValidation;
using IronNet.Core.Interfaces;

namespace TestAPI.Business.Common.Validators;

/// <summary>
/// Reusable validator for Guid identifiers.
/// Supports Guid, nullable Guid and string-based identifiers (e.g. route or query values).
/// </summary>
/// <example>
/// Include(new GuidValidator&lt;DownloadBackupQuery&gt;(localizationService, x => x.Id, "Validations.Backup.Id.Required"));
/// </example>
public class GuidValidator<T> : AbstractValidator<T> where T : class
{
    // Default localization keys used when no feature-specific key is provided.
    private const string DefaultRequiredKey = "Validations.Common.Id.Required";
    private const string DefaultInvalidFormatKey = "Validations.Common.Id.InvalidFormat";

    /// <summary>
    /// Validates a required Guid property. Guid.Empty is treated as missing.
    /// </summary>
    public GuidValidator(
        ILocalizationService localizationService,
        Expression<Func<T, Guid>> selector,
        string requiredKey = DefaultRequiredKey)
    {
        // NotEmpty rejects Guid.Empty (00000000-0000-0000-0000-000000000000).
        RuleFor(selector)
            .NotEmpty()
            .WithMessage(_ => localizationService.Translate(requiredKey));
    }

    /// <summary>
    /// Validates a nullable Guid property.
    /// When optional, null is accepted but Guid.Empty is still rejected.
    /// </summary>
    public GuidValidator(
        ILocalizationService localizationService,
        Expression<Func<T, Guid?>> selector,
        bool isOptional,
        string requiredKey = DefaultRequiredKey)
    {
        // A value must be provided unless the field is explicitly optional.
        if (!isOptional)
        {
            RuleFor(selector)
                .NotNull()
                .WithMessage(_ => localizationService.Translate(requiredKey));
        }

        // If a value is provided, it must not be Guid.Empty. Null passes this rule.
        RuleFor(selector)
            .NotEqual(Guid.Empty)
            .WithMessage(_ => localizationService.Translate(requiredKey));
    }

    /// <summary>
    /// Validates a string property that must contain a valid, non-empty Guid.
    /// </summary>
    public GuidValidator(
        ILocalizationService localizationService,
        Expression<Func<T, string?>> selector,
        string requiredKey = DefaultRequiredKey,
        string invalidFormatKey = DefaultInvalidFormatKey)
    {
        // Stop at the first failure so an empty value does not also report an invalid format.
        RuleFor(selector)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage(_ => localizationService.Translate(requiredKey))
            .Must(BeValidGuid)
            .WithMessage(_ => localizationService.Translate(invalidFormatKey));
    }

    /// <summary>
    /// Checks that the value can be parsed as a Guid and is not Guid.Empty.
    /// </summary>
    private static bool BeValidGuid(string? value)
        => Guid.TryParse(value, out Guid result) && result != Guid.Empty;
}