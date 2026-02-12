namespace APW.ProductAPI;
using APW.Models;
using Microsoft.EntityFrameworkCore;

    public class ProductDb : DbContext
    {
        public ProductDb(DbContextOptions<ProductDb> options)
        : base(options) { }

        public DbSet<Product> Products { get; set; }
    }
