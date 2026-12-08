namespace Domain.Rooms;

public record RoomImageId(Guid Value)
{
    public static RoomImageId Empty() => new(Guid.Empty);
    public static RoomImageId New() => new(Guid.NewGuid());
    public override string ToString() => Value.ToString();
}