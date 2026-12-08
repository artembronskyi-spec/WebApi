using Domain.Amenities;

namespace Domain.Rooms;

public class RoomAmenity
{
    public RoomId RoomId { get; }
    public Room? Room { get; private set; }

    public AmenityId AmenityId { get; }
    public Amenity? Amenity { get; private set; }

    private RoomAmenity(RoomId roomId, AmenityId amenityId)
    {
        RoomId = roomId;
        AmenityId = amenityId;
    }

    public static RoomAmenity New(RoomId roomId, AmenityId amenityId) =>
        new(roomId, amenityId);
}