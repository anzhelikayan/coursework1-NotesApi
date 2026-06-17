using NotesApi.Repositories;
using NotesApi.Services;

namespace NotesApi.Tests;

internal sealed class TestContext
{
    public TestContext()
    {
        Users = new InMemoryUserRepository();
        Categories = new InMemoryCategoryRepository();
        Notes = new InMemoryNoteRepository();

        UserService = new UserService(Users, Notes);
        CategoryService = new CategoryService(Categories, Notes);
        NoteService = new NoteService(Notes, Users, Categories);
    }

    public InMemoryUserRepository Users { get; }
    public InMemoryCategoryRepository Categories { get; }
    public InMemoryNoteRepository Notes { get; }
    public UserService UserService { get; }
    public CategoryService CategoryService { get; }
    public NoteService NoteService { get; }
}
