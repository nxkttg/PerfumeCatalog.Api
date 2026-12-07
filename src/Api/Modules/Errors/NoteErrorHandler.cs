using Application.Notes.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Api.Modules.Errors;

public static class NoteErrorHandler
{
    public static ObjectResult ToObjectResult(this NoteError error)
    {
        var statusCode = error switch
        {
            NoteAlreadyExistsError => StatusCodes.Status409Conflict,
            NoteNotFoundError => StatusCodes.Status404NotFound,
            UnhandledNoteError => StatusCodes.Status500InternalServerError,
            _ => throw new NotImplementedException($"Note error handler is not implemented for {error.GetType().Name}")
        };

        return new ObjectResult(new ProblemDetails
        {
            Title = error.GetType().Name,
            Detail = error.Message,
            Status = statusCode
        })
        {
            StatusCode = statusCode
        };
    }
}
