using Api.Dtos;
using FluentValidation;

namespace Api.Validators;

public class PerfumeDetailsDtoValidator : AbstractValidator<PerfumeDetailsDto>
{
    public PerfumeDetailsDtoValidator()
    {
        RuleFor(x => x.Concentration).MaximumLength(50);
        RuleFor(x => x.VolumeMl).GreaterThan(0).When(x => x.VolumeMl.HasValue);
        RuleFor(x => x.ReleaseYear).InclusiveBetween(1700, 2100).When(x => x.ReleaseYear.HasValue);
        RuleFor(x => x.Longevity).MaximumLength(100);
    }
}

public class CreatePerfumeDtoValidator : AbstractValidator<CreatePerfumeDto>
{
    public CreatePerfumeDtoValidator()
    {
        RuleFor(x => x.Title).NotEmpty().Length(3, 255);
        RuleFor(x => x.Description).NotEmpty().Length(3, 500);
        RuleFor(x => x.NoteIds).NotEmpty();
        RuleForEach(x => x.NoteIds).NotEmpty();
        RuleFor(x => x.Details!).SetValidator(new PerfumeDetailsDtoValidator()).When(x => x.Details is not null);
    }
}

public class UpdatePerfumeDtoValidator : AbstractValidator<UpdatePerfumeDto>
{
    public UpdatePerfumeDtoValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Title).NotEmpty().Length(3, 255);
        RuleFor(x => x.Description).NotEmpty().Length(3, 500);
        RuleFor(x => x.NoteIds).NotEmpty();
        RuleForEach(x => x.NoteIds).NotEmpty();
        RuleFor(x => x.Details!).SetValidator(new PerfumeDetailsDtoValidator()).When(x => x.Details is not null);
    }
}
