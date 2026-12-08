using Domain.Rooms;

namespace Api.Dtos;

public record UpdateRoomDto(
    string Number,
    string Description,
    decimal PricePerNight,
    bool IsAvailable,
    int Floor,
    RoomType Type,
    IReadOnlyList<Guid>? AmenityIds = null,
    RoomAttributes? Attributes = null);