using Domain.Bookings;

namespace Domain.Rooms;

public class Room
{
    public RoomId Id { get; }
    public string Number { get; private set; }
    public string Description { get; private set; }
    public decimal PricePerNight { get; private set; }
    public bool IsAvailable { get; private set; }
    public int Floor { get; private set; }
    public RoomType Type { get; private set; }
    public DateTime CreatedAt { get; }
    public DateTime? UpdatedAt { get; private set; }
    public RoomAttributes Attributes { get; private set; } = RoomAttributes.Empty();

    public ICollection<RoomAmenity> Amenities { get; private set; } = [];
    public ICollection<RoomImage> Images { get; private set; } = [];
    public ICollection<Booking> Bookings { get; private set; } = [];

    private Room(
        RoomId id,
        string number,
        string description,
        decimal pricePerNight,
        bool isAvailable,
        int floor,
        RoomType type,
        DateTime createdAt,
        DateTime? updatedAt)
    {
        Id = id;
        Number = number;
        Description = description;
        PricePerNight = pricePerNight;
        IsAvailable = isAvailable;
        Floor = floor;
        Type = type;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
    }

    public static Room New(
        RoomId id,
        string number,
        string description,
        decimal pricePerNight,
        int floor,
        RoomType type,
        RoomAttributes? attributes = null)
    {
        return new Room(
            id,
            number,
            description,
            pricePerNight,
            true,
            floor,
            type,
            DateTime.UtcNow,
            null)
        {
            Attributes = attributes ?? RoomAttributes.Empty()
        };
    }

    public void UpdateDetails(
        string number,
        string description,
        decimal pricePerNight,
        bool isAvailable,
        int floor,
        RoomType type,
        RoomAttributes? attributes = null)
    {
        Number = number;
        Description = description;
        PricePerNight = pricePerNight;
        IsAvailable = isAvailable;
        Floor = floor;
        Type = type;
        Attributes = attributes ?? RoomAttributes.Empty();
        UpdatedAt = DateTime.UtcNow;
    }
}