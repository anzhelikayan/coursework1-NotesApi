namespace NotesApi.Exceptions;

public abstract class ApiException : Exception
{
    protected ApiException(string message, string errorCode, int statusCode) : base(message)
    {
        ErrorCode = errorCode;
        StatusCode = statusCode;
    }

    public string ErrorCode { get; }
    public int StatusCode { get; }
}
