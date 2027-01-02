using Devora.Services.Common;

namespace Devora.Services.Authentication;

/// <summary>Creates the expected errors of sign-in and session handling.</summary>
public static class AuthenticationErrors
{
    /// <summary>
    /// Used for an unknown account, a wrong password and a temporary lockout alike,
    /// so that the answer never reveals whether the account exists.
    /// </summary>
    public static BusinessException InvalidCredentials()
    {
        return new BusinessException(
            BusinessErrorType.Unauthenticated,
            "AUTH_INVALID_CREDENTIALS",
            "Invalid email/username or password. Repeated failures lock sign-in for a short time.");
    }

    public static BusinessException AccountUnavailable()
    {
        return new BusinessException(
            BusinessErrorType.Forbidden,
            "AUTH_ACCOUNT_UNAVAILABLE",
            "This account has been locked or banned. Please contact support.");
    }

    public static BusinessException EmailNotVerified()
    {
        return new BusinessException(
            BusinessErrorType.Forbidden,
            "AUTH_EMAIL_NOT_VERIFIED",
            "Please verify your email address before signing in.");
    }

    public static BusinessException InvalidSession()
    {
        return new BusinessException(
            BusinessErrorType.Unauthenticated,
            "AUTH_INVALID_SESSION",
            "Your session has ended. Please sign in again.");
    }
}
