using Domain.Rooms;

namespace Api.Dtos;

public record RoomDto(
    Guid Id,
    string Number,
    string Description,
    decimal PricePerNight,
    bool IsAvailable,
    int Floor,
    RoomType Type,
    DateTime CreatedAt)
{
    public static RoomDto FromDomainModel(Room room) =>
        new(room.Id.Value, room.Number, room.Description, room.PricePerNight, room.IsAvailable, room.Floor, room.Type, room.CreatedAt);
}

public record CreateRoomDto(
    string Number,
    string Description,
    decimal PricePerNight,
    int Floor,
    RoomType Type,
    IReadOnlyList<Guid>? AmenityIds = null);