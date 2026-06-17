using NotesApi.Models;

namespace NotesApi.Repositories;

public interface IUserRepository : IRepository<UserProfile>
{
    UserProfile? FindByUserName(string userName);
    UserProfile? FindByEmail(string email);
}
