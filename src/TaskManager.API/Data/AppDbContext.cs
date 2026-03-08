using Microsoft.EntityFrameworkCore;
using TaskManager.API.Models;

namespace TaskManager.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<TaskItem> Tasks { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Category> Categories { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure TaskItem
        modelBuilder.Entity<TaskItem>(entity =>
        {
            entity.HasIndex(t => t.UserId);
            entity.HasIndex(t => t.Status);
            entity.Property(t => t.Status)
                  .HasConversion<string>();
            entity.Property(t => t.Priority)
                  .HasConversion<string>();
        });

        // Configure User -> TaskItems (one-to-many)
        modelBuilder.Entity<User>()
            .HasMany(u => u.Tasks)
            .WithOne(t => t.User)
            .HasForeignKey(t => t.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // Configure Category -> TaskItems (one-to-many, optional)
        modelBuilder.Entity<Category>()
            .HasMany(c => c.Tasks)
            .WithOne(t => t.Category)
            .HasForeignKey(t => t.CategoryId)
            .OnDelete(DeleteBehavior.SetNull);

        // Seed data
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Work", ColorHex = "#3B82F6" },
            new Category { Id = 2, Name = "Personal", ColorHex = "#10B981" },
            new Category { Id = 3, Name = "Learning", ColorHex = "#F59E0B" }
        );
    }
}
