using NotesApi.Models;

namespace NotesApi.Repositories;

public interface ICategoryRepository : IRepository<Category>
{
    Category? FindByName(string name);
}
