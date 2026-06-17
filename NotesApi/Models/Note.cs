namespace NotesApi.Models;

public sealed class Note : IEntity
{
    public Note(Guid ownerId, Guid? categoryId, string title, string content, bool isPinned)
    {
        Id = Guid.NewGuid();
        OwnerId = ownerId;
        CategoryId = categoryId;
        Title = title.Trim();
        Content = content.Trim();
        IsPinned = isPinned;
        CreatedAtUtc = DateTime.UtcNow;
        UpdatedAtUtc = CreatedAtUtc;
    }

    public Guid Id { get; }
    public Guid OwnerId { get; private set; }
    public Guid? CategoryId { get; private set; }
    public string Title { get; private set; }
    public string Content { get; private set; }
    public bool IsPinned { get; private set; }
    public bool IsArchived { get; private set; }
    public DateTime CreatedAtUtc { get; }
    public DateTime UpdatedAtUtc { get; private set; }

    public void Update(Guid? categoryId, string title, string content, bool isPinned, bool isArchived)
    {
        CategoryId = categoryId;
        Title = title.Trim();
        Content = content.Trim();
        IsPinned = isPinned;
        IsArchived = isArchived;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void SetPinned(bool isPinned)
    {
        IsPinned = isPinned;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void SetArchived(bool isArchived)
    {
        IsArchived = isArchived;
        UpdatedAtUtc = DateTime.UtcNow;
    }
}
