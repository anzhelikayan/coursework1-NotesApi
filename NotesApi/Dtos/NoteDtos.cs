using System.ComponentModel.DataAnnotations;

namespace NotesApi.Dtos;

public sealed record CreateNoteRequest(
    Guid OwnerId,
    Guid? CategoryId,
    [Required, StringLength(120, MinimumLength = 1)] string Title,
    [Required, StringLength(5000, MinimumLength = 1)] string Content,
    bool IsPinned);

public sealed record UpdateNoteRequest(
    Guid? CategoryId,
    [Required, StringLength(120, MinimumLength = 1)] string Title,
    [Required, StringLength(5000, MinimumLength = 1)] string Content,
    bool IsPinned,
    bool IsArchived);

public sealed record SetArchiveRequest(bool IsArchived);

public sealed record SetPinnedRequest(bool IsPinned);

public sealed class NoteQuery
{
    public Guid? OwnerId { get; set; }
    public Guid? CategoryId { get; set; }
    public bool? IsArchived { get; set; }
    public string? Search { get; set; }
}

public sealed record NoteResponse(
    Guid Id,
    Guid OwnerId,
    string OwnerUserName,
    Guid? CategoryId,
    string? CategoryName,
    string Title,
    string Content,
    bool IsPinned,
    bool IsArchived,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc);
