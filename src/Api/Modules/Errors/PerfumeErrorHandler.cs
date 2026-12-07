using Application.Perfumes.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Api.Modules.Errors;

public static class PerfumeErrorHandler
{
    public static ObjectResult ToObjectResult(this PerfumeError error)
    {
        var statusCode = error switch
        {
            PerfumeAlreadyExistsError => StatusCodes.Status409Conflict,
            PerfumeNotFoundError or PerfumeNotesNotFoundError => StatusCodes.Status404NotFound,
            UnhandledPerfumeError => StatusCodes.Status500InternalServerError,
            _ => throw new NotImplementedException($"Perfume error handler is not implemented for {error.GetType().Name}")
        };

        var problem = new ProblemDetails
        {
            Title = error.GetType().Name,
            Detail = error.Message,
            Status = statusCode
        };

        if (error is PerfumeNotesNotFoundError notesNotFound)
        {
            problem.Extensions["missingNoteIds"] = notesNotFound.MissingNoteIds.Select(id => id.Value).ToArray();
        }

        return new ObjectResult(problem)
        {
            StatusCode = statusCode
        };
    }
}
