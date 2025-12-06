using Demo_API_With_Reposetries.Models;
using Demo_API_With_Reposetries.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Demo_API_With_Reposetries.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        IProductServices _productService;
        public ProductController(IProductServices productServices)
        {
            _productService = productServices;
        }

        [HttpGet]
        public IEnumerable<Product> GetProducts() 
        {
            return _productService.GetProducts();    // return all products here Useing IproductServices variable colling method
                                                     
        }
        [HttpGet("{id}")]
        public IActionResult GetProductById(int id)
        {
            //var product = from i in _productService.GetProductById(int id) where i.id == id select i;
            var product = _productService.GetProductById(id);
            if (product == null)
            {
                return BadRequest("Id Not Matched");
            }
            return Ok(product);
        }
        [HttpPost]
        public IActionResult AddProduct(Product product)
        {
            if (product == null)
            {
                return BadRequest();
            }
            _productService.AddProduct(product);
            return Ok(product);
        }

        [HttpPut]
        public IActionResult UpdateProduct(int id, Product product)
        {
            var p1 = _productService.UpdateProduct(id, product);
            if (p1 == null)
            { 
              return BadRequest("Id Not Matched");
            }
            return Ok(p1);
        }
    }
}
