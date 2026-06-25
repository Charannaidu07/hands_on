using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using HandsOn.Core.Entities;
using HandsOn.Core.Dtos;
using HandsOn.Infrastructure.Data;

namespace HandsOn.Infrastructure.Services
{
    /// <summary>
    /// Code 8: Service showcasing advanced EF Core 8.0 querying techniques:
    /// 1. Eager Loading (.Include)
    /// 2. Explicit Loading (.Entry().Reference().Load())
    /// 3. No-Tracking Queries (.AsNoTracking)
    /// 4. Query Projections (.Select to DTO)
    /// </summary>
    public class EfQueryDemoService
    {
        private readonly AppDbContext _context;

        public EfQueryDemoService(AppDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        /// <summary>
        /// Eager Loading: Fetches products along with their category in a single JOIN query.
        /// </summary>
        public async Task<List<Product>> GetProductsEagerlyAsync()
        {
            return await _context.Products
                .Include(p => p.Category)
                .ToListAsync();
        }

        /// <summary>
        /// No-Tracking Query: Optimized query that bypasses EF change tracker. Best for Read-Only operations.
        /// </summary>
        public async Task<List<Product>> GetProductsNoTrackingAsync()
        {
            return await _context.Products
                .AsNoTracking()
                .ToListAsync();
        }

        /// <summary>
        /// Explicit Loading: Load Category on demand for a product that is already tracked in memory.
        /// </summary>
        public async Task LoadCategoryExplicitlyAsync(Product product)
        {
            if (product == null) throw new ArgumentNullException(nameof(product));
            
            // Check if already tracked by context
            var entry = _context.Entry(product);
            if (entry.State == EntityState.Detached)
            {
                _context.Products.Attach(product);
            }

            // Explicitly load the Category reference
            await entry.Reference(p => p.Category).LoadAsync();
        }

        /// <summary>
        /// Projection Query: Generates SQL SELECT with only the requested fields. Very efficient.
        /// </summary>
        public async Task<List<ProductSummaryDto>> GetProductSummariesAsync()
        {
            return await _context.Products
                .Select(p => new ProductSummaryDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Price = p.Price,
                    CategoryName = p.Category != null ? p.Category.Name : "N/A"
                })
                .ToListAsync();
        }
    }
}
