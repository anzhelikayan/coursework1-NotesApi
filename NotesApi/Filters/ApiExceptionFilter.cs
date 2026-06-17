using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using NotesApi.Dtos;
using NotesApi.Exceptions;

namespace NotesApi.Filters;

public sealed class ApiExceptionFilter : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        if (context.Exception is ApiException apiException)
        {
            context.Result = new ObjectResult(new ErrorResponse(apiException.ErrorCode, apiException.Message))
            {
                StatusCode = apiException.StatusCode
            };
            context.ExceptionHandled = true;
            return;
        }

        context.Result = new ObjectResult(new ErrorResponse("server_error", "Unexpected server error."))
        {
            StatusCode = StatusCodes.Status500InternalServerError
        };
        context.ExceptionHandled = true;
    }
}
