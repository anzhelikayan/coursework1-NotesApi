using Microsoft.AspNetCore.Mvc;
using NotesApi.Dtos;
using NotesApi.Services;

namespace NotesApi.Controllers;

[ApiController]
[Route("api/notes")]
public sealed class NotesController : ControllerBase
{
    private readonly INoteService _notes;

    public NotesController(INoteService notes)
    {
        _notes = notes;
    }

    [HttpGet]
    public ActionResult<IReadOnlyCollection<NoteResponse>> Search([FromQuery] NoteQuery query)
    {
        return Ok(_notes.Search(query));
    }

    [HttpGet("{id:guid}")]
    public ActionResult<NoteResponse> GetById(Guid id)
    {
        return Ok(_notes.GetById(id));
    }

    [HttpPost]
    public ActionResult<NoteResponse> Create(CreateNoteRequest request)
    {
        var note = _notes.Create(request);
        return CreatedAtAction(nameof(GetById), new { id = note.Id }, note);
    }

    [HttpPut("{id:guid}")]
    public ActionResult<NoteResponse> Update(Guid id, UpdateNoteRequest request)
    {
        return Ok(_notes.Update(id, request));
    }

    [HttpPatch("{id:guid}/archive")]
    public ActionResult<NoteResponse> SetArchived(Guid id, SetArchiveRequest request)
    {
        return Ok(_notes.SetArchived(id, request));
    }

    [HttpPatch("{id:guid}/pin")]
    public ActionResult<NoteResponse> SetPinned(Guid id, SetPinnedRequest request)
    {
        return Ok(_notes.SetPinned(id, request));
    }

    [HttpDelete("{id:guid}")]
    public IActionResult Delete(Guid id)
    {
        _notes.Delete(id);
        return NoContent();
    }
}
