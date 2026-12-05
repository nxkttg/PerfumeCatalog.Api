namespace Domain.Photos;

public record PhotoId(Guid Value)
{
    public static PhotoId New() => new(Guid.NewGuid());
    public static PhotoId Empty() => new(Guid.Empty);
    public override string ToString() => Value.ToString();
}
