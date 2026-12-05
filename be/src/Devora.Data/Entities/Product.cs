using System;
using System.Collections.Generic;
using NpgsqlTypes;

namespace Devora.Data.Entities;

public partial class Product
{
    public Guid Id { get; set; }

    public Guid SellerId { get; set; }

    public Guid CategoryId { get; set; }

    public string Title { get; set; } = null!;

    public string Slug { get; set; } = null!;

    public string Description { get; set; } = null!;

    public long Price { get; set; }

    public string Currency { get; set; } = null!;

    public string LicenseType { get; set; } = null!;

    public string LicenseTerms { get; set; } = null!;

    public DateTime OriginalityConfirmedAt { get; set; }

    public string? DemoUrl { get; set; }

    public List<string> TechStack { get; set; } = null!;

    public string Status { get; set; } = null!;

    public Guid? CurrentVersionId { get; set; }

    public DateTime? PublishedAt { get; set; }

    public string? TakedownReason { get; set; }

    public NpgsqlTsVector? SearchTsv { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual Category Category { get; set; } = null!;

    public virtual ICollection<Conversation> Conversations { get; set; } = new List<Conversation>();

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public virtual ICollection<PaymentAttempt> PaymentAttempts { get; set; } = new List<PaymentAttempt>();

    public virtual ICollection<ProductComment> ProductComments { get; set; } = new List<ProductComment>();

    public virtual ICollection<ProductEmbedding> ProductEmbeddings { get; set; } = new List<ProductEmbedding>();

    public virtual ProductMedium? ProductMedium { get; set; }

    public virtual ICollection<ProductPageView> ProductPageViews { get; set; } = new List<ProductPageView>();

    public virtual ProductVersion? ProductVersion { get; set; }

    public virtual ICollection<ProductVersion> ProductVersions { get; set; } = new List<ProductVersion>();

    public virtual SellerProfile Seller { get; set; } = null!;

    public virtual ICollection<SupportTicket> SupportTickets { get; set; } = new List<SupportTicket>();

    public virtual ICollection<WishlistItem> WishlistItems { get; set; } = new List<WishlistItem>();

    public virtual ICollection<Tag> Tags { get; set; } = new List<Tag>();
}
