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
        public void AddProduct(Product p)
        {
            context.products.Add(p);
            context.SaveChanges();
        }


        [HttpDelete("RemoveProduct")]
        public void RemoveProduct(int id)
        {
            Product p = context.products.FirstOrDefault(p => p.ProductId == id);
            if (p == null)
            {
            }
            else
            {
                context.products.Remove(p);
                context.SaveChanges();
            }
        }


        [HttpPatch("UpdateProductPrice")]
        public void UpdateProductPrice(int id, double newPrice)
        {
            Product p = context.products.FirstOrDefault(p => p.ProductId == id);
            
            p.ProductPrice = newPrice;

            context.SaveChanges();
        }


        [HttpPatch("UpdateProductName")]
        public void UpdateProductName(int id, string newName)
        {
            Product p = context.products.FirstOrDefault(p => p.ProductId == id);

            p.ProductName = newName;
            context.SaveChanges();
        }


        [HttpPut("UpdateProduct")]
        public void UpdateProduct(int id, Product newProduct)
        {
            Product p = context.products.FirstOrDefault(p => p.ProductId == id);
            
            p.ProductName = newProduct.ProductName;
            p.ProductDescription = newProduct.ProductDescription;
            p.ProductPrice = newProduct.ProductPrice;
            
            context.SaveChanges();
        }


        [HttpGet("GetProduct")]
        public Product GetProduct(int id) 
        {
            Product p = context.products.FirstOrDefault(p => p.ProductId == id);
            return p;
        }


        [HttpGet("GetAllProducts")]
        public List<Product> GetAllProducts()
        {
            List<Product> products = context.products.ToList();
            return products;
        }


        [HttpGet("GetByName")]
        public List<Product> GetByName(string name)
        {
            List<Product> products = context.products.Where(p => p.ProductName.Contains(name)).ToList();
            return products;
        }
    }
}
