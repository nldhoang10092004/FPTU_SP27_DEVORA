using Devora.Data;
using Devora.Data.Entities;
using Microsoft.Extensions.DependencyInjection;

namespace Devora.IntegrationTests.Infrastructure;

/// <summary>Creates synthetic products for the tests.</summary>
public static class TestProducts
{
    public static async Task<Guid> CreateAsync(IServiceProvider services, Guid sellerId, string status = "DRAFT")
    {
        using var scope = services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<DevoraDbContext>();
        var id = Guid.NewGuid();
        var takedownReason = status == "SUSPENDED" ? "Synthetic reason" : null;

        dbContext.SellerProfiles.Add(new SellerProfile
        {
            UserId = sellerId,
            ShopName = $"Synthetic shop {id}",
            Specialties = [],
            VerificationStatus = "UNVERIFIED"
        });
        var category = new Category
        {
            Id = Guid.NewGuid(),
            Name = $"Synthetic category {id}",
            Slug = $"synthetic-{id}",
            IsActive = true
        };
        dbContext.Categories.Add(category);
        dbContext.Products.Add(new Product
        {
            Id = id,
            SellerId = sellerId,
            CategoryId = category.Id,
            Title = "Synthetic product",
            Slug = $"synthetic-{id}",
            Description = "Synthetic data",
            Price = 100_000,
            Currency = "VND",
            LicenseType = "PERSONAL",
            LicenseTerms = "Synthetic terms",
            OriginalityConfirmedAt = DateTime.UtcNow,
            TechStack = [],
            Status = status,
            TakedownReason = takedownReason
        });
        await dbContext.SaveChangesAsync();

        return id;
    }
}
