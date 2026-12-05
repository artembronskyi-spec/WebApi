using Domain.Rooms;

namespace Api.Dtos;

public record UpdateRoomDto(
    string Number,
    decimal PricePerNight,
    bool IsAvailable,
    int Floor,
    RoomType Type);
