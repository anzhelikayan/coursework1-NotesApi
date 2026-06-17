using System.Collections.Concurrent;
using NotesApi.Models;

namespace NotesApi.Repositories;

public abstract class InMemoryRepository<T> : IRepository<T> where T : class, IEntity
{
    private readonly ConcurrentDictionary<Guid, T> _items = new();

    public IReadOnlyCollection<T> GetAll()
    {
        return _items.Values.ToArray();
    }

    public T? GetById(Guid id)
    {
        return _items.TryGetValue(id, out var item) ? item : null;
    }

    public bool Exists(Guid id)
    {
        return _items.ContainsKey(id);
    }

    public void Add(T entity)
    {
        _items[entity.Id] = entity;
    }

    public void Update(T entity)
    {
        _items[entity.Id] = entity;
    }

    public bool Delete(Guid id)
    {
        return _items.TryRemove(id, out _);
    }
}
