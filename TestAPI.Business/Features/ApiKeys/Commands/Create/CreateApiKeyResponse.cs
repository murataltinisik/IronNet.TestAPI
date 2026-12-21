namespace TestAPI.Business.Features.ApiKeys.Commands.Create;

public class CreateApiKeyResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// The full API key (prefix + secret), shown to the caller only
    /// once, at creation time. Never retrievable again afterward — only
    /// the hash is stored, so if this is lost, a new key must be created.
    /// </summary>
    public string ApiKey { get; set; } = string.Empty;
}

