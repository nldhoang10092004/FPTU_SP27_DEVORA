namespace Devora.Services.Authentication;

public static class AuthenticationAuditActions
{
    public const string SignedIn = "AUTH.SIGNED_IN";
    public const string SignInFailed = "AUTH.SIGN_IN_FAILED";
    public const string LockedOut = "AUTH.LOCKED_OUT";
    public const string SignedOut = "AUTH.SIGNED_OUT";
    public const string SignedOutEverywhere = "AUTH.SIGNED_OUT_ALL";
    public const string RefreshTokenReused = "AUTH.TOKEN_REUSE";
}
