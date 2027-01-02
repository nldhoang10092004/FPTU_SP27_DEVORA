using Microsoft.EntityFrameworkCore;

namespace Devora.Data;

public partial class DevoraDbContext
{
    /// <summary>Applies every mapping that the scaffold cannot generate. Add new ones here.</summary>
    partial void OnModelCreatingPartial(ModelBuilder modelBuilder)
    {
        ConfigureVectorColumns(modelBuilder);
        ConfigureAccounts(modelBuilder);
    }
}
