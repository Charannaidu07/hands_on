using System;
using System.Threading.Tasks;
using HandsOn.Core.Entities;
using HandsOn.Core.Interfaces;
using HandsOn.Infrastructure.Data;

namespace HandsOn.Infrastructure.Repositories
{
    /// <summary>
    /// Coordinates transaction-style operations across multiple repositories.
    /// Ensures single DbContext sharing and commit synchronization.
    /// </summary>
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        private IProductRepository? _products;
        private IRepository<Category>? _categories;
        private bool _disposed;

        public UnitOfWork(AppDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public IProductRepository Products => 
            _products ??= new ProductRepository(_context);

        public IRepository<Category> Categories => 
            _categories ??= new GenericRepository<Category>(_context);

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    _context.Dispose();
                }
                _disposed = true;
            }
        }
    }
}
