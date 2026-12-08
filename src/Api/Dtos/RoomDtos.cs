using Domain.Rooms;

namespace Api.Dtos;

public record RoomImageDto(
    Guid Id,
    string OriginalName)
{
    public static RoomImageDto FromDomainModel(RoomImage image) => new(
        Id: image.Id.Value,
        OriginalName: image.OriginalName);
}

public record RoomDto(
    Guid Id,
    string Number,
    string Description,
    decimal PricePerNight,
    bool IsAvailable,
    int Floor,
    RoomType Type,
    RoomAttributes? Attributes,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    IReadOnlyList<AmenityDto> Amenities,
    IReadOnlyList<RoomImageDto> Images)
{
    public static RoomDto FromDomainModel(Room room) => new(
        Id: room.Id.Value,
        Number: room.Number,
        Description: room.Description,
        PricePerNight: room.PricePerNight,
        IsAvailable: room.IsAvailable,
        Floor: room.Floor,
        Type: room.Type,
        Attributes: room.Attributes,
        CreatedAt: room.CreatedAt,
        UpdatedAt: room.UpdatedAt,
        Amenities: room.Amenities
            .Where(x => x.Amenity is not null)
            .Select(x => AmenityDto.FromDomainModel(x.Amenity!))
            .ToList(),
        Images: room.Images
            .Select(RoomImageDto.FromDomainModel)
            .ToList());
}

public record CreateRoomDto(
    string Number,
    string Description,
    decimal PricePerNight,
    int Floor,
    RoomType Type,
    IReadOnlyList<Guid>? AmenityIds = null,
    RoomAttributes? Attributes = null);