using NotesApi.Dtos;
using NotesApi.Exceptions;
using NotesApi.Models;
using NotesApi.Repositories;

namespace NotesApi.Services;

public sealed class UserService : IUserService
{
    private readonly IUserRepository _users;
    private readonly INoteRepository _notes;

    public UserService(IUserRepository users, INoteRepository notes)
    {
        _users = users;
        _notes = notes;
    }

    public IReadOnlyCollection<UserResponse> GetAll()
    {
        return _users.GetAll()
            .OrderBy(user => user.UserName)
            .Select(user => user.ToResponse())
            .ToArray();
    }

    public UserResponse GetById(Guid id)
    {
        return GetExistingUser(id).ToResponse();
    }

    public UserResponse Create(CreateUserRequest request)
    {
        var userName = NormalizeRequired(request.UserName, "User name");
        var displayName = NormalizeRequired(request.DisplayName, "Display name");
        var email = NormalizeRequired(request.Email, "Email");

        EnsureUserNameIsUnique(userName);
        EnsureEmailIsUnique(email);

        var user = new UserProfile(userName, displayName, email);
        _users.Add(user);

        return user.ToResponse();
    }

    public UserResponse Update(Guid id, UpdateUserRequest request)
    {
        var user = GetExistingUser(id);
        var userName = NormalizeRequired(request.UserName, "User name");
        var displayName = NormalizeRequired(request.DisplayName, "Display name");
        var email = NormalizeRequired(request.Email, "Email");

        EnsureUserNameIsUnique(userName, id);
        EnsureEmailIsUnique(email, id);

        user.Update(userName, displayName, email);
        _users.Update(user);

        return user.ToResponse();
    }

    public void Delete(Guid id)
    {
        _ = GetExistingUser(id);

        if (_notes.HasNotesForOwner(id))
        {
            throw new BusinessRuleException("User cannot be deleted while notes belong to this user.");
        }

        _users.Delete(id);
    }

    private UserProfile GetExistingUser(Guid id)
    {
        if (id == Guid.Empty)
        {
            throw new BusinessRuleException("User id is required.");
        }

        return _users.GetById(id) ?? throw new NotFoundException("User was not found.");
    }

    private void EnsureUserNameIsUnique(string userName, Guid? currentUserId = null)
    {
        var existing = _users.FindByUserName(userName);
        if (existing is not null && existing.Id != currentUserId)
        {
            throw new ConflictException("User name already exists.");
        }
    }

    private void EnsureEmailIsUnique(string email, Guid? currentUserId = null)
    {
        var existing = _users.FindByEmail(email);
        if (existing is not null && existing.Id != currentUserId)
        {
            throw new ConflictException("Email already exists.");
        }
    }

    private static string NormalizeRequired(string value, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new BusinessRuleException($"{fieldName} is required.");
        }

        return value.Trim();
    }
}
