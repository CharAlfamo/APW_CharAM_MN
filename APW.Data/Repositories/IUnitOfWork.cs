using APW.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task = System.Threading.Tasks.Task;


namespace APW.Data.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        IGenericRepository<Product> ProductRepository { get; }
        IGenericRepository<Category> CategoryRepository { get; }
        IGenericRepository<Inventory> InventoryRepository { get; }
        IGenericRepository<Supplier> SupplierRepository { get; }

        Task SaveAsync();
    }
}
