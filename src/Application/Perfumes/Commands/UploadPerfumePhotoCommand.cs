using Application.Common.Interfaces;
using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Application.Perfumes.Exceptions;
using Domain.Perfumes;
using Domain.Photos;
using FluentValidation;
using LanguageExt;
using MediatR;
using static LanguageExt.Prelude;

namespace Application.Perfumes.Commands;

public record UploadPerfumePhotoCommand : IRequest<Either<PerfumeError, Photo>>
{
    public required Guid PerfumeId { get; init; }
    public required string FileName { get; init; }
    public required Stream Content { get; init; }
}

public class UploadPerfumePhotoCommandHandler(
    IPhotoRepository photoRepository,
    IPerfumeQueries perfumeQueries,
    IFileStorage fileStorage)
    : IRequestHandler<UploadPerfumePhotoCommand, Either<PerfumeError, Photo>>
{
    public async Task<Either<PerfumeError, Photo>> Handle(UploadPerfumePhotoCommand request, CancellationToken cancellationToken)
    {
        var perfumeId = new PerfumeId(request.PerfumeId);
        var perfume = await perfumeQueries.GetByIdAsync(perfumeId, cancellationToken);

        return await perfume.Match(
            Some: p => UploadPhoto(p, request, cancellationToken),
            None: () => Task.FromResult(Left<PerfumeError, Photo>(new PerfumeNotFoundError(perfumeId))));
    }

    private async Task<Either<PerfumeError, Photo>> UploadPhoto(
        Perfume perfume,
        UploadPerfumePhotoCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            var photo = Photo.New(PhotoId.New(), request.FileName, perfume.Id);
            await photoRepository.AddAsync(photo, cancellationToken);
            await fileStorage.UploadAsync(request.Content, photo.GetFilePath(), cancellationToken);

            return Right<PerfumeError, Photo>(photo);
        }
        catch (Exception exception)
        {
            return Left<PerfumeError, Photo>(new UnhandledPerfumeError(perfume.Id, exception));
        }
    }
}

public class UploadPerfumePhotoCommandValidator : AbstractValidator<UploadPerfumePhotoCommand>
{
    public UploadPerfumePhotoCommandValidator()
    {
        RuleFor(x => x.PerfumeId).NotEmpty();
        RuleFor(x => x.FileName).NotEmpty().MaximumLength(255);
        RuleFor(x => x.Content).NotNull();
    }
}
