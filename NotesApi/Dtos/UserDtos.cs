using System.ComponentModel.DataAnnotations;

namespace NotesApi.Dtos;

public sealed record CreateUserRequest(
    [Required, StringLength(40, MinimumLength = 3)] string UserName,
    [Required, StringLength(80, MinimumLength = 2)] string DisplayName,
    [Required, EmailAddress, StringLength(120)] string Email);

public sealed record UpdateUserRequest(
    [Required, StringLength(40, MinimumLength = 3)] string UserName,
    [Required, StringLength(80, MinimumLength = 2)] string DisplayName,
    [Required, EmailAddress, StringLength(120)] string Email);

public sealed record UserResponse(
    Guid Id,
    string UserName,
    string DisplayName,
    string Email,
    DateTime CreatedAtUtc);
