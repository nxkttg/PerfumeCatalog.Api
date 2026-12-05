namespace Domain.Perfumes;

public record PerfumeId(Guid Value)
{
    public static PerfumeId New() => new(Guid.NewGuid());
    public static PerfumeId Empty() => new(Guid.Empty);
    public override string ToString() => Value.ToString();
}
