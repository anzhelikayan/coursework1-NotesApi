using NotesApi.Models;

namespace NotesApi.Repositories;

public sealed class InMemoryCategoryRepository : InMemoryRepository<Category>, ICategoryRepository
{
    public Category? FindByName(string name)
    {
        return GetAll().FirstOrDefault(category =>
            string.Equals(category.Name, name.Trim(), StringComparison.OrdinalIgnoreCase));
    }
}
