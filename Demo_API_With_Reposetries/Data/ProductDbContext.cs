using Demo_API_With_Reposetries.Models;
using Microsoft.EntityFrameworkCore;

namespace Demo_API_With_Reposetries.Data
{
    public class ProductDbContext:DbContext
    {
        public ProductDbContext(DbContextOptions<ProductDbContext>options):base (options)
        {

        }

        public DbSet<Product> Products { get; set; }
    }
}
