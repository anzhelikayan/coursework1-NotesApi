using NotesApi.Dtos;
using NotesApi.Exceptions;
using Xunit;

namespace NotesApi.Tests;

public sealed class NoteServiceTests
{
    [Fact]
    public void Create_AddsNote_WhenOwnerAndCategoryExist()
    {
        var context = new TestContext();
        var user = context.UserService.Create(new CreateUserRequest("student", "Course Student", "student@example.com"));
        var category = context.CategoryService.Create(new CreateCategoryRequest("Study", "#3366FF"));

        var note = context.NoteService.Create(new CreateNoteRequest(
            user.Id,
            category.Id,
            "Prepare coursework",
            "Write Web API and unit tests.",
            true));

        Assert.Equal(user.Id, note.OwnerId);
        Assert.Equal(category.Id, note.CategoryId);
        Assert.Equal("student", note.OwnerUserName);
        Assert.Equal("Study", note.CategoryName);
        Assert.True(note.IsPinned);
    }

    [Fact]
    public void Create_ThrowsNotFound_WhenOwnerDoesNotExist()
    {
        var context = new TestContext();
        var request = new CreateNoteRequest(Guid.NewGuid(), null, "Title", "Content", false);

        Assert.Throws<NotFoundException>(() => context.NoteService.Create(request));
    }

    [Fact]
    public void Search_FiltersByTextAndArchivedState()
    {
        var context = new TestContext();
        var user = context.UserService.Create(new CreateUserRequest("student", "Course Student", "student@example.com"));
        var first = context.NoteService.Create(new CreateNoteRequest(user.Id, null, "Algorithms", "Repeat sorting algorithms.", false));
        _ = context.NoteService.Create(new CreateNoteRequest(user.Id, null, "Shopping", "Buy notebooks.", false));

        context.NoteService.SetArchived(first.Id, new SetArchiveRequest(true));

        var result = context.NoteService.Search(new NoteQuery
        {
            Search = "sort",
            IsArchived = true
        });

        var note = Assert.Single(result);
        Assert.Equal(first.Id, note.Id);
    }

    [Fact]
    public void Update_ThrowsNotFound_WhenCategoryDoesNotExist()
    {
        var context = new TestContext();
        var user = context.UserService.Create(new CreateUserRequest("student", "Course Student", "student@example.com"));
        var note = context.NoteService.Create(new CreateNoteRequest(user.Id, null, "Title", "Content", false));

        var request = new UpdateNoteRequest(Guid.NewGuid(), "Title", "Content", false, false);

        Assert.Throws<NotFoundException>(() => context.NoteService.Update(note.Id, request));
    }
}
