namespace TestAPI.Business.Features.SystemControl.Queries.GetSystemInfo;

public class GetSystemInfoResponse
{
    public ApplicationInfoItemDto Application { get; set; } = new();
    public ServerInfoItemDto Server { get; set; } = new();
    public RuntimeInfoItemDto Runtime { get; set; } = new();
    public TimeInfoItemDto Time { get; set; } = new();
    public DatabaseInfoItemDto Database { get; set; } = new();
    public CacheInfoItemDto Cache { get; set; } = new();
}