using Catalog.API.Data.entities;
using Microsoft.EntityFrameworkCore;

namespace Catalog.API.Data.Context
{
    public class ProductContext:DbContext
    {
        public ProductContext(DbContextOptions<ProductContext> optionsBuilder):base(optionsBuilder)
        {
            
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>().HasIndex(i => i.Name).IsUnique();
        }
        public DbSet<Product> products { get; set; }
    }
}
