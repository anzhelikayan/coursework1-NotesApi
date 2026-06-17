using NotesApi.Dtos;

namespace NotesApi.Services;

public interface IUserService
{
    IReadOnlyCollection<UserResponse> GetAll();
    UserResponse GetById(Guid id);
    UserResponse Create(CreateUserRequest request);
    UserResponse Update(Guid id, UpdateUserRequest request);
    void Delete(Guid id);
}
