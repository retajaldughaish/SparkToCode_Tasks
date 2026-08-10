using Microsoft.AspNetCore.Mvc;
using WebAPIProject.Models;

namespace WebAPIProject.Controllers
{
    [ApiController]
    [Route("Product")]
    public class ProductController : ControllerBase
    {
        private  ProjectContext context;

        public ProductController(ProjectContext _context)
        {
            context = _context;
        }


        [HttpPost("AddProduct")]
        public IActionResult AddProduct(Product p)
        {
            context.products.Add(p);
            context.SaveChanges();
            return Ok(p.ProductId);
        }


        [HttpDelete("RemoveProduct")]
        public IActionResult RemoveProduct(int id)
        {
            Product p = context.products.FirstOrDefault(p => p.ProductId == id);
            if (p == null)
            {
                return NotFound("Product not found");
            }
            else
            {
                context.products.Remove(p);
                context.SaveChanges();
                return Ok("Product removed successfully");
            }
        }


        [HttpPatch("UpdateProductPrice")]
        public IActionResult UpdateProductPrice(int id, double newPrice)
        {
            Product p = context.products.FirstOrDefault(p => p.ProductId == id);
            
            p.ProductPrice = newPrice;

            context.SaveChanges();

            return Ok();
        }


        [HttpPatch("UpdateProductName")]
        public IActionResult UpdateProductName(int id, string newName)
        {
            Product p = context.products.FirstOrDefault(p => p.ProductId == id);

            p.ProductName = newName;

            context.SaveChanges();

            return Ok();
        }


        [HttpPut("UpdateProduct")]
        public IActionResult UpdateProduct(int id, Product newProduct)
        {
            Product p = context.products.FirstOrDefault(p => p.ProductId == id);
            
            p.ProductName = newProduct.ProductName;

            p.ProductDescription = newProduct.ProductDescription;
            
            p.ProductPrice = newProduct.ProductPrice;
            
            context.SaveChanges();

            return Ok();
        }


        [HttpGet("GetProduct")]
        public IActionResult GetProduct(int id) 
        {
            Product p = context.products.FirstOrDefault(p => p.ProductId == id);
            return Ok(p);
        }


        [HttpGet("GetAllProducts")]
        public IActionResult GetAllProducts()
        {
            List<Product> products = context.products.ToList();
            return Ok(products);
        }


        [HttpGet("GetByName")]
        public IActionResult GetByName(string name)
        {
            List<Product> products = context.products.Where(p => p.ProductName.Contains(name)).ToList();
            return Ok(products);
        }
    }
}
