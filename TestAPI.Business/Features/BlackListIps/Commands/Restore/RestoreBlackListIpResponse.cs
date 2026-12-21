namespace TestAPI.Business.Features.BlackListIps.Commands.Restore;

public class RestoreBlackListIpResponse
{
    // The unique identifier of the restored blacklisted IP record.
    public Guid Id { get; set; }

    // The IP address that was restored to the blacklist.
    public string IpAddress { get; set; } = string.Empty;
}