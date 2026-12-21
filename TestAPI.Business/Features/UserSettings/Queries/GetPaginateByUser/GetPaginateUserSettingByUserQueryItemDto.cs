using TestAPI.Entity.Enums;

namespace TestAPI.Business.Features.UserSettings.Queries.GetPaginateByUser;

public class GetPaginateUserSettingByUserQueryItemDto
{
    /// <summary>The unique identifier of the setting.</summary>
    public Guid Id { get; set; }

    /// <summary>The setting key.</summary>
    public UserSettingKeyType Key { get; set; }

    /// <summary>The stored setting value.</summary>
    public string Value { get; set; } = string.Empty;

    /// <summary>The date and time the setting was created.</summary>
    public DateTime CreatedAt { get; set; }
}