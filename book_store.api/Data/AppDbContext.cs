using book_store.api.Models;
using Microsoft.EntityFrameworkCore;

namespace book_store.api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options): DbContext(options)
{
     public DbSet<Category> Categories => Set<Category>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Category>(entity =>
        {
            entity.ToTable("Categories");

        // Primary Key
        entity.HasKey(c => c.Id);

        entity.Property(c => c.Id)
              .IsRequired();

        entity.Property(c => c.Name)
              .HasMaxLength(100)
              .IsRequired();

        // Unique Category Name
        entity.HasIndex(c => c.Name)
              .IsUnique();
        });
    }
}
