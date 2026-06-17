using NotesApi.Dtos;

namespace NotesApi.Services;

public interface INoteService
{
    IReadOnlyCollection<NoteResponse> Search(NoteQuery query);
    NoteResponse GetById(Guid id);
    NoteResponse Create(CreateNoteRequest request);
    NoteResponse Update(Guid id, UpdateNoteRequest request);
    NoteResponse SetArchived(Guid id, SetArchiveRequest request);
    NoteResponse SetPinned(Guid id, SetPinnedRequest request);
    void Delete(Guid id);
}
