using NotesApi.Dtos;
using NotesApi.Exceptions;
using Xunit;

namespace NotesApi.Tests;

public sealed class UserServiceTests
{
    [Fact]
    public void Create_ThrowsConflict_ForDuplicateEmail()
    {
        var context = new TestContext();
        context.UserService.Create(new CreateUserRequest("first", "First User", "same@example.com"));

        Assert.Throws<ConflictException>(() =>
            context.UserService.Create(new CreateUserRequest("second", "Second User", "same@example.com")));
    }

    [Fact]
    public void Delete_ThrowsBusinessRule_WhenUserOwnsNotes()
    {
        var context = new TestContext();
        var user = context.UserService.Create(new CreateUserRequest("student", "Course Student", "student@example.com"));
        context.NoteService.Create(new CreateNoteRequest(user.Id, null, "Title", "Content", false));

        Assert.Throws<BusinessRuleException>(() => context.UserService.Delete(user.Id));
    }
}
