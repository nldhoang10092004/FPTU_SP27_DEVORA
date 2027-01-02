namespace Devora.Api.Authentication;

/// <summary>Policy names for [Authorize(Policy = ...)]. Ownership of a record is checked in the service.</summary>
public static class AuthorizationPolicies
{
    public const string Buyer = "buyer";
    public const string Seller = "seller";
    public const string Admin = "admin";
}
