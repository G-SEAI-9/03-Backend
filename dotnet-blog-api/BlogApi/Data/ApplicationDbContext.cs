using BlogApi.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace BlogApi.Data;

// * Ziel:
// IdentityDbContext & Posts → Identity-Tabellen (AspNetUsers, …) und Posts bereitstellen
// DateTimeOffset            → als Zahl (long) speichern
// Constraints & Cascade     → Längen und 1:n-Beziehung konfigurieren
public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<User, IdentityRole<Guid>, Guid>(options)
{
    public DbSet<Post> Posts => Set<Post>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        // Der SQLite-Provider kann DateTimeOffset als Text hier nicht sortieren.
        // Für unsere UTC-Werte verwenden wir deshalb Zahlen.
        configurationBuilder
            .Properties<DateTimeOffset>()
            .HaveConversion<DateTimeOffsetToBinaryConverter>();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder); // Identity-Tabellen konfigurieren: Schlüssel, Indizes, Beziehungen

        modelBuilder.Entity<User>(user =>
        {
            user.Property(u => u.Name).HasMaxLength(100).IsRequired();
        });

        modelBuilder.Entity<Post>(post =>
        {
            post.Property(p => p.Title).HasMaxLength(200).IsRequired();
            post.Property(p => p.Content).HasMaxLength(10_000).IsRequired();

            // One user has many posts. Deleting a user deletes their posts.
            post.HasOne(p => p.User)
                .WithMany(u => u.Posts)
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
