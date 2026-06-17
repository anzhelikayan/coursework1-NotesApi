using NotesApi.Models;

namespace NotesApi.Dtos;

public static class MappingExtensions
{
    public static UserResponse ToResponse(this UserProfile user)
    {
        return new UserResponse(user.Id, user.UserName, user.DisplayName, user.Email, user.CreatedAtUtc);
    }

    public static CategoryResponse ToResponse(this Category category)
    {
        return new CategoryResponse(category.Id, category.Name, category.Color, category.CreatedAtUtc);
    }

    public static NoteResponse ToResponse(this Note note, UserProfile owner, Category? category)
    {
        return new NoteResponse(
            note.Id,
            note.OwnerId,
            owner.UserName,
            note.CategoryId,
            category?.Name,
            note.Title,
            note.Content,
            note.IsPinned,
            note.IsArchived,
            note.CreatedAtUtc,
            note.UpdatedAtUtc);
    }
}
