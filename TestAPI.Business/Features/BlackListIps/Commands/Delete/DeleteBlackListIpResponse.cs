namespace TestAPI.Business.Features.BlackListIps.Commands.Delete;

public class DeleteBlackListIpResponse
{
    // The unique identifier of the deleted blacklisted IP record.
    public Guid Id { get; set; }

    // The IP address that was removed from the blacklist.
    public string IpAddress { get; set; } = string.Empty;
}