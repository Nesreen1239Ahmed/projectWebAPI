using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using ProjectWebAPI.IRepository;
using ProjectWebAPI.Models;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ProjectWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
       public ICategoryRepository categoryRepository { get;  }

        public CategoryController(ICategoryRepository _categoryRepository)

        {
            categoryRepository = _categoryRepository;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            List<Category> categories = categoryRepository.GetAll();
            return Ok(categories);
        }

        [HttpPost]
        public IActionResult add(Category category)
        {
            categoryRepository.Add(category);
            categoryRepository.Save();
            return CreatedAtAction("GetById", new {id= category.Id},category);


        }

        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            Category category = categoryRepository.GetById(id);
            return Ok(category);
        }


        [HttpDelete("{id:int}")]
        public IActionResult DeleteById(int id)
        {
            Category category = categoryRepository.GetById(id);
            category.IsDeleted = true;
            categoryRepository.Update(category);
            categoryRepository.Save();

            return NoContent();
        }


    }
}
