using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using HandsOn.Core.Entities;

namespace HandsOn.Infrastructure.Data
{
    /// <summary>
    /// Advanced EF Core 8.0 DbContext.
    /// Implements automated auditing (CreatedAt, UpdatedAt), global soft-delete query filters,
    /// and Fluent API configuration for entities.
    /// </summary>
    public class AppDbContext : DbContext
    {
        public DbSet<Product> Products => Set<Product>();
        public DbSet<Category> Categories => Set<Category>();

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Fluent API Configurations
            
            // 1. Category Configurations
            modelBuilder.Entity<Category>(entity =>
            {
                entity.HasKey(c => c.Id);
                entity.Property(c => c.Name)
                    .IsRequired()
                    .HasMaxLength(100);
                entity.Property(c => c.Description)
                    .HasMaxLength(500);

                // Global query filter for soft delete
                entity.HasQueryFilter(c => !c.IsDeleted);
            });

            // 2. Product Configurations
            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity.Property(p => p.Name)
                    .IsRequired()
                    .HasMaxLength(150);
                entity.Property(p => p.Description)
                    .HasMaxLength(1000);
                entity.Property(p => p.Price)
                    .HasPrecision(18, 2);
                
                // One-to-Many Relationship configuration
                entity.HasOne(p => p.Category)
                    .WithMany(c => c.Products)
                    .HasForeignKey(p => p.CategoryId)
                    .OnDelete(DeleteBehavior.Restrict); // Avoid cascading hard-deletes, handle via soft-delete

                // Global query filter for soft delete
                entity.HasQueryFilter(p => !p.IsDeleted);

                // Index on Product Name for search optimization
                entity.HasIndex(p => p.Name);
            });

            // Seed Data
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Electronics", Description = "Devices, gadgets, and accessories", IsDeleted = false },
                new Category { Id = 2, Name = "Books", Description = "Physical books and e-books", IsDeleted = false },
                new Category { Id = 3, Name = "Apparel", Description = "Clothing and activewear", IsDeleted = false }
            );

            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Smartphone X", Description = "Latest 5G flagship phone", Price = 999.99m, StockQuantity = 50, CategoryId = 1, IsDeleted = false },
                new Product { Id = 2, Name = "Ultrabook 14", Description = "Slim and light laptop for professionals", Price = 1249.99m, StockQuantity = 25, CategoryId = 1, IsDeleted = false },
                new Product { Id = 3, Name = "C# in Depth", Description = "Complete guide to advanced C# features", Price = 45.50m, StockQuantity = 100, CategoryId = 2, IsDeleted = false },
                new Product { Id = 4, Name = "Design Patterns Explained", Description = "Master architectural patterns", Price = 59.99m, StockQuantity = 80, CategoryId = 2, IsDeleted = false },
                new Product { Id = 5, Name = "Running Shoes", Description = "Comfortable marathon trainers", Price = 120.00m, StockQuantity = 60, CategoryId = 3, IsDeleted = false }
            );
        }

        /// <summary>
        /// Overrides SaveChangesAsync to automatically handle soft-delete conversion and auditing.
        /// </summary>
        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var entries = ChangeTracker.Entries()
                .Where(e => e.Entity is BaseEntity && (e.State == EntityState.Added || e.State == EntityState.Modified || e.State == EntityState.Deleted));

            foreach (var entry in entries)
            {
                var entity = (BaseEntity)entry.Entity;

                if (entry.State == EntityState.Added)
                {
                    entity.CreatedAt = DateTime.UtcNow;
                    entity.IsDeleted = false;
                }
                else if (entry.State == EntityState.Modified)
                {
                    entity.UpdatedAt = DateTime.UtcNow;
                    // Don't modify original CreatedAt
                    entry.Property(nameof(BaseEntity.CreatedAt)).IsModified = false;
                }
                else if (entry.State == EntityState.Deleted)
                {
                    // Intercept hard delete and convert to soft delete
                    entry.State = EntityState.Modified;
                    entity.IsDeleted = true;
                    entity.UpdatedAt = DateTime.UtcNow;
                    
                    // Don't modify original CreatedAt
                    entry.Property(nameof(BaseEntity.CreatedAt)).IsModified = false;
                }
            }

            return await base.SaveChangesAsync(cancellationToken);
        }
    }
}
