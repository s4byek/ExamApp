using ExamApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace ExamApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private static readonly List<Category> Categories = new()
    {
        new Category { Id = 1, Name = "Hardware", Description = "Computer hardware" },
        new Category { Id = 2, Name = "Software", Description = "Computer software" }
    };

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(Categories);
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var category = Categories.FirstOrDefault(x => x.Id == id);

        if (category == null)
        {
            return NotFound();
        }

        return Ok(category);
    }
}
