using NotesApi.Dtos;
using NotesApi.Exceptions;
using NotesApi.Models;
using NotesApi.Repositories;

namespace NotesApi.Services;

public sealed class NoteService : INoteService
{
    private readonly INoteRepository _notes;
    private readonly IUserRepository _users;
    private readonly ICategoryRepository _categories;

    public NoteService(INoteRepository notes, IUserRepository users, ICategoryRepository categories)
    {
        _notes = notes;
        _users = users;
        _categories = categories;
    }

    public IReadOnlyCollection<NoteResponse> Search(NoteQuery query)
    {
        var notes = _notes.GetAll().AsEnumerable();

        if (query.OwnerId.HasValue)
        {
            notes = notes.Where(note => note.OwnerId == query.OwnerId.Value);
        }

        if (query.CategoryId.HasValue)
        {
            notes = notes.Where(note => note.CategoryId == query.CategoryId.Value);
        }

        if (query.IsArchived.HasValue)
        {
            notes = notes.Where(note => note.IsArchived == query.IsArchived.Value);
        }

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var search = query.Search.Trim();
            notes = notes.Where(note =>
                note.Title.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                note.Content.Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        return notes
            .OrderByDescending(note => note.IsPinned)
            .ThenByDescending(note => note.UpdatedAtUtc)
            .Select(ToResponse)
            .ToArray();
    }

    public NoteResponse GetById(Guid id)
    {
        return ToResponse(GetExistingNote(id));
    }

    public NoteResponse Create(CreateNoteRequest request)
    {
        var owner = GetExistingUser(request.OwnerId);
        var category = GetOptionalCategory(request.CategoryId);
        var title = NormalizeRequired(request.Title, "Title");
        var content = NormalizeRequired(request.Content, "Content");

        var note = new Note(owner.Id, category?.Id, title, content, request.IsPinned);
        _notes.Add(note);

        return note.ToResponse(owner, category);
    }

    public NoteResponse Update(Guid id, UpdateNoteRequest request)
    {
        var note = GetExistingNote(id);
        var category = GetOptionalCategory(request.CategoryId);
        var title = NormalizeRequired(request.Title, "Title");
        var content = NormalizeRequired(request.Content, "Content");

        note.Update(category?.Id, title, content, request.IsPinned, request.IsArchived);
        _notes.Update(note);

        return ToResponse(note);
    }

    public NoteResponse SetArchived(Guid id, SetArchiveRequest request)
    {
        var note = GetExistingNote(id);
        note.SetArchived(request.IsArchived);
        _notes.Update(note);

        return ToResponse(note);
    }

    public NoteResponse SetPinned(Guid id, SetPinnedRequest request)
    {
        var note = GetExistingNote(id);
        note.SetPinned(request.IsPinned);
        _notes.Update(note);

        return ToResponse(note);
    }

    public void Delete(Guid id)
    {
        _ = GetExistingNote(id);
        _notes.Delete(id);
    }

    private Note GetExistingNote(Guid id)
    {
        if (id == Guid.Empty)
        {
            throw new BusinessRuleException("Note id is required.");
        }

        return _notes.GetById(id) ?? throw new NotFoundException("Note was not found.");
    }

    private UserProfile GetExistingUser(Guid id)
    {
        if (id == Guid.Empty)
        {
            throw new BusinessRuleException("Owner id is required.");
        }

        return _users.GetById(id) ?? throw new NotFoundException("Owner was not found.");
    }

    private Category? GetOptionalCategory(Guid? id)
    {
        if (!id.HasValue)
        {
            return null;
        }

        if (id.Value == Guid.Empty)
        {
            throw new BusinessRuleException("Category id is invalid.");
        }

        return _categories.GetById(id.Value) ?? throw new NotFoundException("Category was not found.");
    }

    private NoteResponse ToResponse(Note note)
    {
        var owner = _users.GetById(note.OwnerId) ?? throw new NotFoundException("Owner was not found.");
        var category = note.CategoryId.HasValue ? _categories.GetById(note.CategoryId.Value) : null;

        return note.ToResponse(owner, category);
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
