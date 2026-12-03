using System.ComponentModel.DataAnnotations;
using Domain.Rooms;

namespace Api.Dtos;

public record RoomDto(
    Guid Id,
    string Number,
    decimal PricePerNight,
    bool IsAvailable,
    int Floor,
    RoomType Type,
    DateTime CreatedAt)
{
    public static RoomDto FromDomainModel(Room room) =>
        new(room.Id, room.Number, room.PricePerNight, room.IsAvailable, room.Floor, room.Type, room.CreatedAt);
}

public record CreateRoomDto(
    [Required, MaxLength(50)] string Number,
    [Range(0.01, 1000000)] decimal PricePerNight,
    [Range(1, 200)] int Floor,
    [Required] RoomType Type);

public record UpdateRoomDto(
    [Required, MaxLength(50)] string Number,
    [Range(0.01, 1000000)] decimal PricePerNight,
    bool IsAvailable,
    [Range(1, 200)] int Floor,
    [Required] RoomType Type);