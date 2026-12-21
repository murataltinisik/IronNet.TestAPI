using IronNet.Core.Exceptions;

namespace TestAPI.Business.Features.UserSessions.Exceptions;

/// <summary>
/// Thrown when an authenticated request carries a token whose session no longer
/// exists — terminated remotely (RemoteLogout) from another device, or expired.
/// Mapped to 401 so the client discards its tokens and redirects to login.
/// Intentionally a single exception for both cases: the client's reaction is the
/// same, and the reason is not exposed.
/// </summary>
public class SessionTerminatedException : UnauthenticatedException
{
    public SessionTerminatedException(string message) : base(message)
    {
    }
}