using Demo_API_With_Reposetries.Data;
using Demo_API_With_Reposetries.Models;

namespace Demo_API_With_Reposetries.Repository
{
    public class ProductService : IProductServices
    {
        ProductDbContext _context;
        public ProductService(ProductDbContext context)   //We use here DbContext
        {
            _context = context;
        }
        public Product AddProduct(Product product)
        {
            _context.Products.Add(product);
            _context.SaveChanges();
            return product;
            
        }

        public Product GetProductById(int id)
        {
            var product = (from i in _context.Products where i.Id == id select i).FirstOrDefault();
            return product;
        }

        public IEnumerable<Product> GetProducts()
        {
            // var products = _context.Products.ToList();
            var products = from i in _context.Products select i;
            return products;
        }

        public Product UpdateProduct(int id,Product product)
        {
            var p1 = (from i in _context.Products where i.Id ==id select i ).FirstOrDefault();
            if (p1 == null)
            {
                return null;
            }
            p1.Name=product.Name;
            p1.Price=product.Price;
            _context.SaveChanges();
            return product;
        }
    }
}
