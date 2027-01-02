using Devora.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Devora.Data.Entities
{
    public partial class User
    {
        /// <summary>citext column, which the scaffold skips. Comparisons ignore upper and lower case.</summary>
        public string Email { get; set; } = null!;
    }
}

namespace Devora.Data
{
    public partial class DevoraDbContext
    {
        private static void ConfigureAccounts(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .Property(user => user.Email)
                .HasColumnName("email")
                .HasColumnType("citext");

            // ux_refresh_tokens_current is unique only for the current token, but the scaffold reads it as
            // "one token per session". With that mapping EF Core deletes the old token on every rotation.
            modelBuilder.Entity<UserSession>()
                .Ignore(session => session.RefreshToken);

            modelBuilder.Entity<RefreshToken>()
                .HasOne(token => token.Session)
                .WithMany()
                .HasForeignKey(token => token.SessionId)
                .HasConstraintName("refresh_tokens_session_id_fkey");
        }
    }
}
