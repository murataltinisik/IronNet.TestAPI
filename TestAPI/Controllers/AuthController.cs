using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using TestAPI.Business.Features.Auth.Commands.Login;
using TestAPI.Business.Features.Auth.Commands.Logout;
using TestAPI.Business.Features.Auth.Commands.Register;
using TestAPI.Business.Features.Auth.Commands.RefreshToken;
using TestAPI.Business.Features.Auth.Commands.ResetPassword;
using TestAPI.Business.Features.Auth.Commands.ForgotPassword;
using TestAPI.Business.Features.Auth.Commands.TwoFactorVerify;

namespace TestAPI.Controllers;

/// <summary>
/// Sign-in and account access: login (with optional two-factor step), registration, token refresh, logout and password reset.
/// </summary>
/// <remarks>
/// Errors use the shared error body (message, errors, errorType, traceId). Every route can also answer
/// 403 when the caller's IP is blacklisted and 500 on an unexpected server error.
/// </remarks>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuthController(IMediator mediator)
        => _mediator = mediator;

    /// <summary>
    /// Signs in with an e-mail address or username and a password. Every attempt is recorded in the login history.
    /// When two-factor authentication is on, a code is e-mailed and the response asks for <c>two-factor-verify</c> instead of returning tokens.
    /// </summary>
    /// <response code="200">Signed in: access and refresh tokens; or a two-factor challenge.</response>
    /// <response code="400">Validation failed, wrong credentials (the same message for an unknown user, so accounts cannot be guessed), or the account is inactive or locked.</response>
    /// <response code="429">Too many requests from this client; retry after the period in the message.</response>
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginCommand command, CancellationToken cancellationToken = default)
        => Ok(await _mediator.Send(command, cancellationToken));

    /// <summary>
    /// Creates a new account for the caller.
    /// </summary>
    /// <response code="200">The account was created and signed in: the body holds the user id, username, e-mail and the access and refresh tokens.</response>
    /// <response code="400">Validation failed, or the e-mail address or username is already taken.</response>
    /// <response code="429">Too many requests from this client; retry after the period in the message.</response>
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterCommand command, CancellationToken cancellationToken = default)
        => Ok(await _mediator.Send(command, cancellationToken));

    /// <summary>
    /// Completes a two-factor login with the e-mailed code and starts a new session.
    /// </summary>
    /// <response code="200">Signed in: access and refresh tokens.</response>
    /// <response code="400">The code is wrong or expired, the user does not exist, or the account was deactivated or locked meanwhile.</response>
    /// <response code="429">Too many requests from this client; retry after the period in the message.</response>
    [HttpPost("two-factor-verify")]
    public async Task<IActionResult> TwoFactorVerify([FromBody] TwoFactorVerifyCommand command, CancellationToken cancellationToken = default)
        => Ok(await _mediator.Send(command, cancellationToken));

    /// <summary>
    /// Exchanges a refresh token for a new access and refresh token pair (rotation).
    /// Reusing an already used refresh token ends the whole session as a theft safeguard.
    /// </summary>
    /// <response code="200">The new token pair.</response>
    /// <response code="400">The refresh token is invalid, expired or reused, the session was ended, or the account is inactive or locked.</response>
    /// <response code="429">Too many requests from this client; retry after the period in the message.</response>
    [HttpPost("refresh-token")]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenCommand command, CancellationToken cancellationToken = default)
        => Ok(await _mediator.Send(command, cancellationToken));

    /// <summary>
    /// Signs the current session out: it is removed from the active sessions and its tokens stop working.
    /// </summary>
    /// <response code="200">Signed out.</response>
    /// <response code="400">The user or the session's login record does not exist.</response>
    /// <response code="401">No valid access token, or the session was ended.</response>
    /// <response code="429">Too many requests from this client; retry after the period in the message.</response>
    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout(CancellationToken cancellationToken = default)
        => Ok(await _mediator.Send(new LogoutCommand(), cancellationToken));

    /// <summary>
    /// Starts a password reset: a one-time code is e-mailed to the account's address (earlier codes become invalid).
    /// </summary>
    /// <response code="200">The code was sent.</response>
    /// <response code="400">Validation failed, no account has this e-mail address, or the account is inactive or locked.</response>
    /// <response code="429">Too many requests from this client; retry after the period in the message.</response>
    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordCommand command, CancellationToken cancellationToken = default)
        => Ok(await _mediator.Send(command, cancellationToken));

    /// <summary>
    /// Sets a new password with the code from <c>forgot-password</c>.
    /// </summary>
    /// <response code="202">The password was changed.</response>
    /// <response code="400">Validation failed (password rules), the code is wrong or expired, or the account does not exist or is inactive or locked.</response>
    /// <response code="429">Too many requests from this client; retry after the period in the message.</response>
    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordCommand command, CancellationToken cancellationToken = default)
        => Accepted(await _mediator.Send(command, cancellationToken));
}
