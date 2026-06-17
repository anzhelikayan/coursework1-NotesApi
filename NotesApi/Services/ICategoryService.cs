using NotesApi.Dtos;

namespace NotesApi.Services;

public interface ICategoryService
{
    IReadOnlyCollection<CategoryResponse> GetAll();
    CategoryResponse GetById(Guid id);
    CategoryResponse Create(CreateCategoryRequest request);
    CategoryResponse Update(Guid id, UpdateCategoryRequest request);
    void Delete(Guid id);
}
