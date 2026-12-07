using Api.Dtos;
using Api.Modules.Errors;
using Application.Common.Interfaces.Queries;
using Application.Notes.Commands;
using Domain.Notes;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("notes")]
public class NotesController(ISender sender, INoteQueries noteQueries) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<NoteDto>>> GetAll(CancellationToken cancellationToken)
    {
        var notes = await noteQueries.GetAllAsync(cancellationToken);
        return Ok(notes.Select(NoteDto.FromDomainModel).ToList());
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<NoteDto>> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        if (id == Guid.Empty)
        {
            ModelState.AddModelError(nameof(id), "Id must not be empty.");
            return ValidationProblem(ModelState);
        }

        var note = await noteQueries.GetByIdAsync(new NoteId(id), cancellationToken);

        return note.Match<ActionResult<NoteDto>>(
            Some: n => NoteDto.FromDomainModel(n),
            None: () => NotFound());
    }

    [HttpPost]
    public async Task<ActionResult<NoteDto>> Create([FromBody] CreateNoteDto request, CancellationToken cancellationToken)
    {
        var command = new CreateNoteCommand { Name = request.Name };
        var result = await sender.Send(command, cancellationToken);

        return result.Match<ActionResult<NoteDto>>(
            Right: note => CreatedAtAction(nameof(GetById), new { id = note.Id.Value }, NoteDto.FromDomainModel(note)),
            Left: error => error.ToObjectResult());
    }
}
