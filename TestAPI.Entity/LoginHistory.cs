using IronNet.Core.Attributes;
using IronNet.Core.Entity;
using TestAPI.Entity.Enums;

namespace TestAPI.Entity;

public class LoginHistory : Entity<Guid>
{
    // The user who attempted to log in. NULL if the account could not be identified.
    [DataSubject]
    public Guid? UserId { get; set; }

    // What the client signed in with: the e-mail address or username it typed.
    [PersonalData]
    public string Identifier { get; set; } = string.Empty;

    // The outcome of the login attempt.
    public LoginStatusType Status { get; set; }

    // The IP address of the client that made the request (supports both IPv4 and IPv6).
    [PersonalData]
    public string? IpAddress { get; set; }

    // The User-Agent header sent by the client's browser or application.
    [PersonalData]
    public string? UserAgent { get; set; }

    // The device type parsed from the User-Agent (e.g. Desktop, Mobile, Tablet).
    [PersonalData]
    public string? DeviceType { get; set; }

    // The browser name parsed from the User-Agent (e.g. Chrome, Safari, Firefox).
    [PersonalData]
    public string? Browser { get; set; }

    // The operating system parsed from the User-Agent (e.g. Windows, macOS, Android).
    [PersonalData]
    public string? OperatingSystem { get; set; }

    // Navigation Properties
    public User? User { get; set; }
}