using Microsoft.AspNetCore.Mvc;
using WebAPIProject.Models;

namespace WebAPIProject.Controllers
{
    //[ApiController]
    //[Route("Category")]
    public class CategoryController  //: ControllerBase
    {
        private ProjectContext context;

        public CategoryController(ProjectContext _context)
        {
            context = _context;
        }

        public void AddCategory(Category c)
        {
            context.categories.Add(c);
            context.SaveChanges();
        }

        public void RemoveCategory(int id)
        {
            Category c = context.categories.FirstOrDefault(c => c.CategoryId == id);
            if (c == null)
            {
            }
            else
            {
                context.categories.Remove(c);
                context.SaveChanges();
            }
        }

        public Category GetCategory(int id)
        {
            Category c = context.categories.FirstOrDefault(c => c.CategoryId == id);
            return c;
        }

        public List<Category> GetAllCategories()
        {
            List<Category> categories = context.categories.ToList();
            return categories;
        }
    }
}
