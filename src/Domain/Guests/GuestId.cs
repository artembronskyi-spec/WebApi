namespace Domain.Guests;

public record GuestId(Guid Value)
{
    public static GuestId Empty() => new(Guid.Empty);
    public static GuestId New() => new(Guid.NewGuid());
    public override string ToString() => Value.ToString();
}