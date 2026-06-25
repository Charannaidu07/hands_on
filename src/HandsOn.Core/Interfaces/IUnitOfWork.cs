using System;
using System.Threading.Tasks;
using HandsOn.Core.Entities;

namespace HandsOn.Core.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IProductRepository Products { get; }
        IRepository<Category> Categories { get; }
        Task<int> SaveChangesAsync();
    }
}
