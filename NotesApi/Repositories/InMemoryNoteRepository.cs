using NotesApi.Models;

namespace NotesApi.Repositories;

public sealed class InMemoryNoteRepository : InMemoryRepository<Note>, INoteRepository
{
    public bool HasNotesForOwner(Guid ownerId)
    {
        return GetAll().Any(note => note.OwnerId == ownerId);
    }

    public bool HasNotesInCategory(Guid categoryId)
    {
        return GetAll().Any(note => note.CategoryId == categoryId);
    }
}
