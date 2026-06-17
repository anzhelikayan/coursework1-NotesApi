namespace NotesApi.Models;

public sealed class UserProfile : IEntity
{
    public UserProfile(string userName, string displayName, string email)
    {
        Id = Guid.NewGuid();
        CreatedAtUtc = DateTime.UtcNow;
        UserName = userName.Trim();
        DisplayName = displayName.Trim();
        Email = email.Trim();
    }

    public Guid Id { get; }
    public string UserName { get; private set; }
    public string DisplayName { get; private set; }
    public string Email { get; private set; }
    public DateTime CreatedAtUtc { get; }

    public void Update(string userName, string displayName, string email)
    {
        UserName = userName.Trim();
        DisplayName = displayName.Trim();
        Email = email.Trim();
    }
}
