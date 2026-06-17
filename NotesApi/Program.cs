using NotesApi.Filters;
using NotesApi.Repositories;
using NotesApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers(options =>
{
    options.Filters.Add<ApiExceptionFilter>();
});

builder.Services.AddSingleton<IUserRepository, InMemoryUserRepository>();
builder.Services.AddSingleton<ICategoryRepository, InMemoryCategoryRepository>();
builder.Services.AddSingleton<INoteRepository, InMemoryNoteRepository>();

builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<INoteService, NoteService>();

var app = builder.Build();

app.MapGet("/", () => Results.Ok(new
{
    Service = "Notes API",
    Version = "1.0",
    Endpoints = new[] { "/api/users", "/api/categories", "/api/notes" }
}));

app.MapControllers();

app.Run();

public partial class Program
{
}
