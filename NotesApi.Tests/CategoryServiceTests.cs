using NotesApi.Dtos;
using NotesApi.Exceptions;
using Xunit;

namespace NotesApi.Tests;

public sealed class CategoryServiceTests
{
    [Fact]
    public void Create_ThrowsConflict_ForDuplicateCategoryName()
    {
        var context = new TestContext();
        context.CategoryService.Create(new CreateCategoryRequest("Work", "#111111"));

        Assert.Throws<ConflictException>(() =>
            context.CategoryService.Create(new CreateCategoryRequest("work", "#222222")));
    }

    [Fact]
    public void Delete_ThrowsBusinessRule_WhenCategoryIsUsedByNote()
    {
        var context = new TestContext();
        var user = context.UserService.Create(new CreateUserRequest("student", "Course Student", "student@example.com"));
        var category = context.CategoryService.Create(new CreateCategoryRequest("Coursework", "#00AA77"));
        context.NoteService.Create(new CreateNoteRequest(user.Id, category.Id, "Plan", "Create project structure.", false));

        Assert.Throws<BusinessRuleException>(() => context.CategoryService.Delete(category.Id));
    }
}
