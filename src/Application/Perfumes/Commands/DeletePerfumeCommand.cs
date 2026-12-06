using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Application.Perfumes.Exceptions;
using Domain.Perfumes;
using FluentValidation;
using LanguageExt;
using MediatR;
using static LanguageExt.Prelude;

namespace Application.Perfumes.Commands;

public record DeletePerfumeCommand : IRequest<Either<PerfumeError, Perfume>>
{
    public required Guid PerfumeId { get; init; }
}

public class DeletePerfumeCommandHandler(
    IPerfumeRepository perfumeRepository,
    IPerfumeQueries perfumeQueries)
    : IRequestHandler<DeletePerfumeCommand, Either<PerfumeError, Perfume>>
{
    public async Task<Either<PerfumeError, Perfume>> Handle(DeletePerfumeCommand request, CancellationToken cancellationToken)
    {
        var perfumeId = new PerfumeId(request.PerfumeId);
        var perfume = await perfumeQueries.GetByIdAsync(perfumeId, cancellationToken);

        return await perfume.Match(
            Some: p => DeleteEntity(p, cancellationToken),
            None: () => Task.FromResult(Left<PerfumeError, Perfume>(new PerfumeNotFoundError(perfumeId))));
    }

    private async Task<Either<PerfumeError, Perfume>> DeleteEntity(Perfume perfume, CancellationToken cancellationToken)
    {
        try
        {
            var deleted = await perfumeRepository.DeleteAsync(perfume, cancellationToken);
            return Right<PerfumeError, Perfume>(deleted);
        }
        catch (Exception exception)
        {
            return Left<PerfumeError, Perfume>(new UnhandledPerfumeError(perfume.Id, exception));
        }
    }
}

public class DeletePerfumeCommandValidator : AbstractValidator<DeletePerfumeCommand>
{
    public DeletePerfumeCommandValidator()
    {
        RuleFor(x => x.PerfumeId).NotEmpty();
    }
}
