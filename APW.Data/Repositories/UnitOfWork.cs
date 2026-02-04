using APW.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task = System.Threading.Tasks.Task;


namespace APW.Data.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ProductDbContext _context;

        private IGenericRepository<Product>? _productRepository;
        private IGenericRepository<Category>? _categoryRepository;
        private IGenericRepository<Inventory>? _inventoryRepository;
        private IGenericRepository<Supplier>? _supplierRepository;

        public UnitOfWork(ProductDbContext context)
        {
            _context = context;
        }

        public IGenericRepository<Product> ProductRepository
            => _productRepository ??= new GenericRepository<Product>(_context);

        public IGenericRepository<Category> CategoryRepository
            => _categoryRepository ??= new GenericRepository<Category>(_context);

        public IGenericRepository<Inventory> InventoryRepository
            => _inventoryRepository ??= new GenericRepository<Inventory>(_context);

        public IGenericRepository<Supplier> SupplierRepository
            => _supplierRepository ??= new GenericRepository<Supplier>(_context);

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
