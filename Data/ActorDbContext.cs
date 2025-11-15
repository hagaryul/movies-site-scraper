using Microsoft.EntityFrameworkCore;
using movies_site_scraper.Models.Domain;

namespace movies_site_scraper.Data;

public class ActorDbContext : DbContext
{
    public ActorDbContext(DbContextOptions<ActorDbContext> options) : base(options)
    {
    }

    public DbSet<Actor> Actors { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure Actor entity
        modelBuilder.Entity<Actor>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(e => e.Rank)
                .IsRequired();

            // Add unique constraint on Rank
            entity.HasIndex(e => e.Rank)
                .IsUnique();

            entity.Property(e => e.ImageUrl)
                .HasMaxLength(500);

            entity.Property(e => e.ProfileUrl)
                .HasMaxLength(500);

            entity.Property(e => e.Bio)
                .HasMaxLength(2000);

            entity.Property(e => e.Source)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(e => e.CreatedAt)
                .IsRequired();

            entity.Property(e => e.UpdatedAt)
                .IsRequired();
        });
    }
}

