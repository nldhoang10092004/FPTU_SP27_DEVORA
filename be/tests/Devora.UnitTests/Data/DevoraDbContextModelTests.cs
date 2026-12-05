using Devora.Data;
using Devora.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Devora.UnitTests.Data;

// Dựng EF model từ code scaffold (không kết nối DB) để bắt lỗi mapping sớm.
public class DevoraDbContextModelTests
{
    private static DevoraDbContext CreateContext() =>
        new(new DbContextOptionsBuilder<DevoraDbContext>()
            .UseNpgsql("Host=localhost;Database=model_only", o => o.UseVector())
            .Options);

    [Fact]
    public void Model_builds_without_errors()
    {
        using var db = CreateContext();
        Assert.NotEmpty(db.Model.GetEntityTypes());
    }

    [Fact]
    public void Model_has_no_hardcoded_schema()
    {
        using var db = CreateContext();
        var withSchema = db.Model.GetEntityTypes()
            .Where(e => e.GetSchema() is not null)
            .Select(e => e.Name)
            .ToList();
        Assert.Empty(withSchema);
    }

    [Theory]
    [InlineData(typeof(ProductEmbedding))]
    [InlineData(typeof(KbChunk))]
    public void Embedding_is_mapped_as_vector(Type entity)
    {
        using var db = CreateContext();
        var property = db.Model.FindEntityType(entity)!.FindProperty("Embedding")!;
        Assert.Equal($"vector({DevoraDbContext.EmbeddingDimensions})", property.GetColumnType());
    }
}
