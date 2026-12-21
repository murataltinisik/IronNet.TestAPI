namespace TestAPI.Business.Features.UserSettings.Commands.Create;

public class CreateUserSettingResponse
{
    /// <summary>The unique identifier of the newly created setting.</summary>
    public Guid Id { get; set; }

    /// <summary>The id of the user this setting belongs to.</summary>
    public Guid UserId { get; set; }

    /// <summary>The setting key as a string representation of <see cref="UserSettingKeyType"/>.</summary>
    public string Key { get; set; } = string.Empty;

    /// <summary>The stored setting value.</summary>
    public string Value { get; set; } = string.Empty;
}