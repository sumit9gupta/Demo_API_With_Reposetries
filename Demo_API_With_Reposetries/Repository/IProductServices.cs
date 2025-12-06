using Demo_API_With_Reposetries.Models;

namespace Demo_API_With_Reposetries.Repository
{
    public interface IProductServices
    {
        public IEnumerable<Product> GetProducts();
        public Product GetProductById(int id);
        public Product AddProduct(Product product);
        public Product UpdateProduct(int id,Product product);
    }
}
