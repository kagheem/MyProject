using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FinalProject_ExpenseTracker.Application;
using FinalProject_ExpenseTracker.Domain;
using FinalProject_ExpenseTracker.Dtos;

namespace FinalProject_ExpenseTracker.Controllers;

[ApiController]
[Route("api/categories")]
[Authorize]
public class CategoriesController : ControllerBase
{
    private readonly CategoryService _service;

    public CategoriesController(CategoryService service)
    {
        _service = service;
    }

    private int CurrentUserId()
    {
        return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    }

    [HttpGet]
    public ActionResult<List<CategoryDto>> GetAll()
    {
        List<CategoryDto> result = _service.GetCategories(CurrentUserId())
            .Select(CategoryDto.FromCategory)
            .ToList();

        return Ok(result);
    }

    [HttpGet("{id}")]
    public ActionResult<CategoryDto> GetOne(int id)
    {
        Category? category = _service.GetCategory(CurrentUserId(), id);

        if (category == null)
        {
            return NotFound();
        }

        return Ok(CategoryDto.FromCategory(category));
    }

    [HttpPost]
    public ActionResult<CategoryDto> Create(CreateCategoryDto dto)
    {
        try
        {
            Category category = _service.AddCategory(CurrentUserId(), dto.Name);

            return CreatedAtAction(
                nameof(GetOne),
                new { id = category.Id },
                CategoryDto.FromCategory(category));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        try
        {
            bool deleted = _service.DeleteCategory(CurrentUserId(), id);

            if (!deleted)
            {
                return NotFound();
            }

            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
