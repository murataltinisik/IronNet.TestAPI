namespace TestAPI.Business;

/// <summary>
/// Extends IronNet's CacheKeys with project-specific key conventions.
/// </summary>
public static partial class CacheKeys
{
    public static string CategoryList(int page, int size) => $"categories:page-{page}:size-{size}";
    public static string UserPermissions(Guid userId) => $"user:{userId}:permissions";
}