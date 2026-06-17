using System.ComponentModel.DataAnnotations;

namespace NotesApi.Dtos;

public sealed record CreateCategoryRequest(
    [Required, StringLength(50, MinimumLength = 2)] string Name,
    [Required, RegularExpression("^#([0-9a-fA-F]{6})$")] string Color);

public sealed record UpdateCategoryRequest(
    [Required, StringLength(50, MinimumLength = 2)] string Name,
    [Required, RegularExpression("^#([0-9a-fA-F]{6})$")] string Color);

public sealed record CategoryResponse(
    Guid Id,
    string Name,
    string Color,
    DateTime CreatedAtUtc);
