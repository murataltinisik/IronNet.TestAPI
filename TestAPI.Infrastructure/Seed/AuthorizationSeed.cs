namespace TestAPI.Infrastructure.Seed;

/// <summary>
/// The roles and permissions the API's commands and queries ask for in their
/// <c>[RequireRole]</c> and <c>[RequirePermission]</c> attributes. They are written by the first
/// migration (<c>HasData</c> in RoleConfiguration / PermissionConfiguration), so a new database
/// can be used at once.
/// </summary>
/// <remarks>
/// The ids are fixed: EF compares seed rows by key, and a new id on every build would make each
/// migration delete and re-insert them. When a feature adds an attribute with a new key, add it
/// here with a new id and create a migration.
/// </remarks>
public static class AuthorizationSeed
{
    // A fixed timestamp for the same reason as the fixed ids.
    public static readonly DateTime SeededAt = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public const string SuperAdmin = "SUPER_ADMIN";

    public static readonly SeedRow[] Roles =
    [
        new("51bcccdc-c94c-5601-9c80-3eb8cff48a90", "SUPER_ADMIN", "Full access to every feature"),
        new("02fc972a-b784-55ae-8092-17af1fdb7ec0", "SYSTEM_MANAGER", "Manages the system: logs, backups, blocked IP addresses, metadata keys, maintenance"),
        new("551978a9-3e76-503f-9b2a-e9632c4024e6", "USER_MANAGER", "Manages users and their sessions"),
    ];

    public static readonly SeedRow[] Permissions =
    [
        new("1fb4a014-2406-5daf-9de6-156be7e54fe8", "ApiKeys.Create", "Create API keys"),
        new("fe791aba-9aa6-57a1-8355-fa27d332ddd8", "ApiKeys.Regenerate", "Regenerate API keys"),
        new("e6a1e0f3-bb99-53cd-8013-d2d2f8498e6a", "ApiKeys.UpdateStatus", "Activate or deactivate API keys"),
        new("beaf3f7c-dfa1-5199-a7d6-4a4d7977c2f2", "ApiKeys.List", "List API keys"),
        new("b7643e1d-bbcb-5491-9f04-a510daf6879e", "AuditLogs.List", "List audit logs"),
        new("ab8aa7cf-6acd-5a5a-87dd-3dc2bac64229", "Backups.Create", "Create backups"),
        new("677ce63e-d6a7-56bf-8dd7-336a64f3345f", "Backups.Download", "Download backups"),
        new("b17216d9-4d3c-52ce-9887-f2593683632e", "Backups.List", "List backups"),
        new("bd20ab0a-2de9-54fb-8523-311c88a5311a", "BlackListIps.Create", "Create blacklisted IP addresses"),
        new("5431dd73-ead3-57bb-bea5-d35e3debf482", "BlackListIps.Delete", "Delete blacklisted IP addresses"),
        new("25bc1296-b886-5cc5-9562-15213e907685", "BlackListIps.Restore", "Restore deleted blacklisted IP addresses"),
        new("78e72521-f9bd-54f9-877e-cf0c7876034d", "BlackListIps.List", "List blacklisted IP addresses"),
        new("701f4278-4358-557e-90d2-af638e1faed7", "Logs.List", "List application logs"),
        new("e2439393-fa1f-52f8-9212-8fc9c0d1c0ae", "MetaDataKey.Create", "Create metadata keys"),
        new("1475b665-75e5-56fb-a71e-8fd5b0253f0e", "MetaDataKey.Delete", "Delete metadata keys"),
        new("93ee4885-8f3a-5df8-911e-2e9abd9d3800", "MetaDataKey.Restore", "Restore deleted metadata keys"),
        new("9d16680b-9223-529f-9b69-60152baf4054", "MetaDataKey.Update", "Update metadata keys"),
        new("633dc36e-e01b-5923-b942-8826d3f398f4", "Permissions.Create", "Create permissions"),
        new("18d52361-0759-5b74-892f-b723c5b99cc2", "Permissions.Delete", "Delete permissions"),
        new("2fa1f735-5bf9-5acb-952d-79a21217f158", "Permissions.List", "List permissions"),
        new("dff47c00-564c-5fbf-98f3-60525a6b1da6", "Permissions.Restore", "Restore deleted permissions"),
        new("de37b37f-107e-5717-aa79-3785d4ad6fdb", "Permissions.Update", "Update permissions"),
        new("feede737-dad6-55be-bba5-c495406f53b9", "Roles.Create", "Create roles"),
        new("1198bc0b-f480-5c7d-9172-7f2d3d0c25dd", "Roles.Delete", "Delete roles"),
        new("a36ab2c2-49cf-5cc0-944e-7f63bd48f307", "Roles.List", "List roles"),
        new("f235c475-7073-5007-9e6d-29330f8a4f56", "Roles.Restore", "Restore deleted roles"),
        new("b236c2c2-76c3-54c9-a5f5-e95b168003af", "Roles.Update", "Update roles"),
        new("11d9081b-5c12-5725-816f-fcf3ffa40f2e", "Sessions.RemoteLogout", "Remotely sign out user sessions"),
        new("780b4fb5-f8f6-5cbf-a629-3e5b6dc19da9", "Sessions.List", "List user sessions"),
        new("a28eb0a7-5422-52eb-84ac-9129745480f0", "System.Maintenance", "Switch maintenance mode of the system"),
        new("ef81c646-88b7-5c68-b407-1c0ecaa8ff26", "UserMetaDatas.Create", "Create user metadata"),
        new("944119e2-365e-52f0-a828-29f0c2f31605", "UserMetaDatas.Delete", "Delete user metadata"),
        new("6b5c3f0d-7e2a-5d41-9c8b-3a1f4e6d2b90", "UserMetaDatas.List", "List user metadata"),
        new("ab4c520c-c323-5263-802c-039c5012c1cf", "UserPermissions.Create", "Create permission assignments"),
        new("235135a1-4926-5dfa-ba90-c97e5bf529b9", "UserPermissions.Delete", "Delete permission assignments"),
        new("ecda8cfc-2814-5e7c-a5e7-926ed514099f", "UserRoles.Create", "Create role assignments"),
        new("73606621-c2e5-5454-ab7d-c8b110cb6a4b", "UserRoles.Delete", "Delete role assignments"),
        new("17ba8dd7-833e-5533-abe9-efbd88043418", "UserSettings.List", "List user settings"),
        new("24cc86a9-d00f-52d3-ad7d-ba7364a15570", "Users.Create", "Create users"),
        new("3d9f6a2e-8b47-5c1e-9a0d-6f2b7e4c1a58", "Users.ErasePersonalData", "Erase the personal data of users (KVKK/GDPR)"),
        new("c1e7b5a4-2f69-5d8b-8e3a-9b0d4f6a2c71", "Users.ExportPersonalData", "Export the personal data of users (KVKK/GDPR)"),
        new("0ae452b6-db0d-5389-82f5-bafd4e33b41f", "Users.Delete", "Delete users"),
        new("7c56eec9-5cb3-5bbf-83e4-ed9b4c2af64f", "Users.List", "List users"),
        new("1c8b03ad-eb48-53cd-b679-e4f89722d6d6", "Users.Restore", "Restore deleted users"),
        new("692ff877-c386-522d-b921-f7c7c0ba366b", "Users.Update", "Update users"),
        new("7467fd7a-60b1-5d0e-9045-b935178ad05f", "Users.UpdatePassword", "Set the password of users"),
        new("60594ce6-091f-5f8e-b3f0-c5d01aa1868d", "VerificationCodes.List", "List verification codes"),
    ];

    public sealed record SeedRow(Guid Id, string Key, string Description)
    {
        public SeedRow(string id, string key, string description) : this(Guid.Parse(id), key, description) { }
    }
}
