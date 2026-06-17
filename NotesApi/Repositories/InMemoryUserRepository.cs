using NotesApi.Models;

namespace NotesApi.Repositories;

public sealed class InMemoryUserRepository : InMemoryRepository<UserProfile>, IUserRepository
{
    public UserProfile? FindByUserName(string userName)
    {
        return GetAll().FirstOrDefault(user =>
            string.Equals(user.UserName, userName.Trim(), StringComparison.OrdinalIgnoreCase));
    }

    public UserProfile? FindByEmail(string email)
    {
        return GetAll().FirstOrDefault(user =>
            string.Equals(user.Email, email.Trim(), StringComparison.OrdinalIgnoreCase));
    }
}
