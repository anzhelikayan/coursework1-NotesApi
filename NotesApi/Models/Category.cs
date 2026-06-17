namespace NotesApi.Models;

public sealed class Category : IEntity
{
    public Category(string name, string color)
    {
        Id = Guid.NewGuid();
        CreatedAtUtc = DateTime.UtcNow;
        Name = name.Trim();
        Color = color.Trim();
    }

    public Guid Id { get; }
    public string Name { get; private set; }
    public string Color { get; private set; }
    public DateTime CreatedAtUtc { get; }

    public void Update(string name, string color)
    {
        Name = name.Trim();
        Color = color.Trim();
    }
}
