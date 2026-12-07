using Api.Dtos;
using Api.Modules.Errors;
using Application.Common.Interfaces.Queries;
using Application.Perfumes.Commands;
using Domain.Perfumes;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("perfumes")]
public class PerfumesController(ISender sender, IPerfumeQueries perfumeQueries) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<PerfumeDto>>> GetAll(CancellationToken cancellationToken)
    {
        var perfumes = await perfumeQueries.GetAllAsync(cancellationToken);
        return Ok(perfumes.Select(PerfumeDto.FromDomainModel).ToList());
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<PerfumeDto>> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        if (id == Guid.Empty)
        {
            ModelState.AddModelError(nameof(id), "Id must not be empty.");
            return ValidationProblem(ModelState);
        }

        var perfume = await perfumeQueries.GetByIdWithNotesAsync(new PerfumeId(id), cancellationToken);

        return perfume.Match<ActionResult<PerfumeDto>>(
            Some: p => PerfumeDto.FromDomainModel(p),
            None: () => NotFound());
    }

    [HttpPost]
    public async Task<ActionResult<PerfumeDto>> Create([FromBody] CreatePerfumeDto request, CancellationToken cancellationToken)
    {
        var command = new CreatePerfumeCommand
        {
            Title = request.Title,
            Description = request.Description,
            NoteIds = request.NoteIds,
            Details = request.Details?.ToDomainModel()
        };

        var result = await sender.Send(command, cancellationToken);

        return await result.Match(
            Right: async perfume =>
            {
                var dto = await LoadDto(perfume, cancellationToken);
                return (ActionResult<PerfumeDto>)CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
            },
            Left: error => Task.FromResult<ActionResult<PerfumeDto>>(error.ToObjectResult()));
    }

    [HttpPut]
    public async Task<ActionResult<PerfumeDto>> Update([FromBody] UpdatePerfumeDto request, CancellationToken cancellationToken)
    {
        var command = new UpdatePerfumeCommand
        {
            PerfumeId = request.Id,
            Title = request.Title,
            Description = request.Description,
            NoteIds = request.NoteIds,
            Details = request.Details?.ToDomainModel()
        };

        var result = await sender.Send(command, cancellationToken);

        return await result.Match(
            Right: async perfume => (ActionResult<PerfumeDto>)Ok(await LoadDto(perfume, cancellationToken)),
            Left: error => Task.FromResult<ActionResult<PerfumeDto>>(error.ToObjectResult()));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var command = new DeletePerfumeCommand { PerfumeId = id };
        var result = await sender.Send(command, cancellationToken);

        return result.Match<IActionResult>(
            Right: _ => NoContent(),
            Left: error => error.ToObjectResult());
    }

    [HttpPost("{id:guid}/images")]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<PhotoDto>> UploadImage([FromRoute] Guid id, IFormFile file, CancellationToken cancellationToken)
    {
        if (file.Length == 0)
        {
            ModelState.AddModelError(nameof(file), "File must not be empty.");
            return ValidationProblem(ModelState);
        }

        await using var stream = file.OpenReadStream();

        var command = new UploadPerfumePhotoCommand
        {
            PerfumeId = id,
            FileName = file.FileName,
            Content = stream
        };

        var result = await sender.Send(command, cancellationToken);

        return result.Match<ActionResult<PhotoDto>>(
            Right: photo => StatusCode(StatusCodes.Status201Created, PhotoDto.FromDomainModel(photo)),
            Left: error => error.ToObjectResult());
    }

    private async Task<PerfumeDto> LoadDto(Perfume perfume, CancellationToken cancellationToken)
    {
        var withNotes = await perfumeQueries.GetByIdWithNotesAsync(perfume.Id, cancellationToken);
        return withNotes.Match(
            Some: PerfumeDto.FromDomainModel,
            None: () => PerfumeDto.FromDomainModel(perfume));
    }
}
