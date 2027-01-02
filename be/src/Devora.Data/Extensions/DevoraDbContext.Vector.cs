using Devora.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Pgvector;

// Bổ sung phần scaffold không sinh được. File nằm NGOÀI thư mục Entities nên
// scripts/scaffold-db.ps1 không ghi đè. Khi thêm cột vector mới, khai báo ở đây.

namespace Devora.Data.Entities
{
    public partial class ProductEmbedding
    {
        /// <summary>vector(1536) — số chiều theo model embedding đã chọn.</summary>
        public Vector Embedding { get; set; } = null!;
    }

    public partial class KbChunk
    {
        /// <summary>vector(1536) — số chiều theo model embedding đã chọn.</summary>
        public Vector Embedding { get; set; } = null!;
    }
}

namespace Devora.Data
{
    public partial class DevoraDbContext
    {
        public const int EmbeddingDimensions = 1536;

        private static void ConfigureVectorColumns(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ProductEmbedding>()
                .Property(e => e.Embedding)
                .HasColumnName("embedding")
                .HasColumnType($"vector({EmbeddingDimensions})");

            modelBuilder.Entity<KbChunk>()
                .Property(e => e.Embedding)
                .HasColumnName("embedding")
                .HasColumnType($"vector({EmbeddingDimensions})");

            // Unique index theo biểu thức (scaffold không sinh được) — đã có trong DB:
            //   ux_categories_name (lower(name)), ux_tags_name (lower(name)),
            //   ux_seller_profiles_shop_name (lower(shop_name)), ix_products_title_trgm.
            // Khi chuyển sang migration phải thêm bằng migrationBuilder.Sql().
        }
    }
}
