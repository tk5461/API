using lessoon1.Models;
using Microsoft.EntityFrameworkCore;

namespace lessoon1.Data
{
    public class ProductsContext : DbContext
    {
        public ProductsContext(DbContextOptions<ProductsContext> options) : base(options) { }

        public DbSet<Product> products => Set<Product>();
        public DbSet<Category> categories => Set<Category>();
        public DbSet<users> users => Set<users>();
        public DbSet<Orders> orders => Set<Orders>();

    }
}
