using NotesApi.Dtos;
using NotesApi.Exceptions;
using NotesApi.Models;
using NotesApi.Repositories;

namespace NotesApi.Services;

public sealed class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categories;
    private readonly INoteRepository _notes;

    public CategoryService(ICategoryRepository categories, INoteRepository notes)
    {
        _categories = categories;
        _notes = notes;
    }

    public IReadOnlyCollection<CategoryResponse> GetAll()
    {
        return _categories.GetAll()
            .OrderBy(category => category.Name)
            .Select(category => category.ToResponse())
            .ToArray();
    }

    public CategoryResponse GetById(Guid id)
    {
        return GetExistingCategory(id).ToResponse();
    }

    public CategoryResponse Create(CreateCategoryRequest request)
    {
        var name = NormalizeRequired(request.Name, "Category name");
        var color = NormalizeRequired(request.Color, "Category color");

        EnsureNameIsUnique(name);

        var category = new Category(name, color);
        _categories.Add(category);

        return category.ToResponse();
    }

    public CategoryResponse Update(Guid id, UpdateCategoryRequest request)
    {
        var category = GetExistingCategory(id);
        var name = NormalizeRequired(request.Name, "Category name");
        var color = NormalizeRequired(request.Color, "Category color");

        EnsureNameIsUnique(name, id);

        category.Update(name, color);
        _categories.Update(category);

        return category.ToResponse();
    }

    public void Delete(Guid id)
    {
        _ = GetExistingCategory(id);

        if (_notes.HasNotesInCategory(id))
        {
            throw new BusinessRuleException("Category cannot be deleted while notes use it.");
        }

        _categories.Delete(id);
    }

    private Category GetExistingCategory(Guid id)
    {
        if (id == Guid.Empty)
        {
            throw new BusinessRuleException("Category id is required.");
        }

        return _categories.GetById(id) ?? throw new NotFoundException("Category was not found.");
    }

    private void EnsureNameIsUnique(string name, Guid? currentCategoryId = null)
    {
        var existing = _categories.FindByName(name);
        if (existing is not null && existing.Id != currentCategoryId)
        {
            throw new ConflictException("Category name already exists.");
        }
    }

    private static string NormalizeRequired(string value, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new BusinessRuleException($"{fieldName} is required.");
        }

        return value.Trim();
    }
}
