namespace Devora.Services.ProductVersions;

/// <summary>Values allowed by ck_product_versions_status.</summary>
public static class ProductVersionStatuses
{
    public const string Draft = "DRAFT";
    public const string Scanning = "SCANNING";
    public const string Ready = "READY";
    public const string Rejected = "REJECTED";
}
