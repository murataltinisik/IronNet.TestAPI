namespace TestAPI.Entity.Enums;

public enum UserSettingKeyType
{
    /// <summary>UI theme preference (e.g. Light, Dark, System).</summary>
    Theme = 1,

    /// <summary>Display language (e.g. tr, en).</summary>
    Language = 2,

    /// <summary>Sidebar/panel extension state (expanded or collapsed).</summary>
    Extension = 3,

    /// <summary>Panel layout type (e.g. Default, Compact, Comfortable).</summary>
    LayoutType = 4,

    /// <summary>Date and time display format (e.g. DD/MM/YYYY, MM/DD/YYYY).</summary>
    DateFormat = 5,

    /// <summary>Timezone preference (e.g. Europe/Istanbul, UTC).</summary>
    Timezone = 6,

    /// <summary>Whether in-app notifications are enabled.</summary>
    NotificationsEnabled = 7,

    /// <summary>Whether email notifications are enabled.</summary>
    EmailNotificationsEnabled = 8,

    /// <summary>Number of items displayed per page in paginated lists.</summary>
    PageSize = 9,

    /// <summary>Default currency for monetary displays (e.g. TRY, USD, EUR).</summary>
    Currency = 10,
}