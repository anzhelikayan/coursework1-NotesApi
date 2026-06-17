using Microsoft.AspNetCore.Mvc;
using NotesApi.Dtos;
using NotesApi.Services;

namespace NotesApi.Controllers;

[ApiController]
[Route("api/categories")]
public sealed class CategoriesController : ControllerBase
{
    private readonly ICategoryService _categories;

    public CategoriesController(ICategoryService categories)
    {
        _categories = categories;
    }

    [HttpGet]
    public ActionResult<IReadOnlyCollection<CategoryResponse>> GetAll()
    {
        return Ok(_categories.GetAll());
    }

    [HttpGet("{id:guid}")]
    public ActionResult<CategoryResponse> GetById(Guid id)
    {
        return Ok(_categories.GetById(id));
    }

    [HttpPost]
    public ActionResult<CategoryResponse> Create(CreateCategoryRequest request)
    {
        var category = _categories.Create(request);
        return CreatedAtAction(nameof(GetById), new { id = category.Id }, category);
    }

    [HttpPut("{id:guid}")]
    public ActionResult<CategoryResponse> Update(Guid id, UpdateCategoryRequest request)
    {
        return Ok(_categories.Update(id, request));
    }

    [HttpDelete("{id:guid}")]
    public IActionResult Delete(Guid id)
    {
        _categories.Delete(id);
        return NoContent();
    }
}
