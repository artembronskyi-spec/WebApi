namespace Domain.Rooms;

public record RoomAttributes(
    string? BedType,
    string? ViewType,
    string? Notes)
{
    public static RoomAttributes Empty() => new(null, null, null);
}