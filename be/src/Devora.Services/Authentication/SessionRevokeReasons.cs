namespace Devora.Services.Authentication;

/// <summary>Values allowed by ck_user_sessions_revoke_reason.</summary>
public static class SessionRevokeReasons
{
    public const string Logout = "LOGOUT";
    public const string LogoutAll = "LOGOUT_ALL";
    public const string PasswordChange = "PASSWORD_CHANGE";
    public const string TokenReuse = "TOKEN_REUSE";
    public const string Admin = "ADMIN";
    public const string SecurityChange = "SECURITY_CHANGE";
}
