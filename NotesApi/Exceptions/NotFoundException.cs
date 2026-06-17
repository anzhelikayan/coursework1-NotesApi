namespace NotesApi.Exceptions;

public sealed class NotFoundException : ApiException
{
    public NotFoundException(string message) : base(message, "not_found", StatusCodes.Status404NotFound)
    {
    }
}
