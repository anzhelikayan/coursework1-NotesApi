using NotesApi.Models;

namespace NotesApi.Repositories;

public interface IRepository<T> where T : class, IEntity
{
    IReadOnlyCollection<T> GetAll();
    T? GetById(Guid id);
    bool Exists(Guid id);
    void Add(T entity);
    void Update(T entity);
    bool Delete(Guid id);
}
