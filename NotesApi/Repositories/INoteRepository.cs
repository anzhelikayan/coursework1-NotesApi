using NotesApi.Models;

namespace NotesApi.Repositories;

public interface INoteRepository : IRepository<Note>
{
    bool HasNotesForOwner(Guid ownerId);
    bool HasNotesInCategory(Guid categoryId);
}
