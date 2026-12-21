namespace TestAPI.Business.Features.ApiKeys.Commands.Regenerate;

public class RegenerateApiKeyResponse
{
    // The full plain-text API key returned once after regeneration. Cannot be retrieved again.
    public string Key { get; set; } = string.Empty;

    // The public prefix portion of the newly generated API key.
    public string Prefix { get; set; } = string.Empty;

    // The UTC datetime when this API key will expire. Null means it never expires.
    public DateTime? ExpiresAt { get; set; }
}