namespace Domain.Rooms;

public class Room
{
    public Guid Id { get; }
    public string Number { get; private set; }
    public decimal PricePerNight { get; private set; }
    public bool IsAvailable { get; private set; }
    public int Floor { get; private set; }
    public RoomType Type { get; private set; }
    public DateTime CreatedAt { get; }

    private Room(Guid id, string number, decimal pricePerNight, bool isAvailable, int floor, RoomType type, DateTime createdAt)
    {
        Id = id;
        Number = number;
        PricePerNight = pricePerNight;
        IsAvailable = isAvailable;
        Floor = floor;
        Type = type;
        CreatedAt = createdAt;
    }

    public static Room New(string number, decimal pricePerNight, int floor, RoomType type)
    {
        return new Room(
            Guid.NewGuid(),
            number,
            pricePerNight,
            true,
            floor,
            type,
            DateTime.UtcNow
        );
    }

    public void UpdateDetails(string number, decimal pricePerNight, bool isAvailable, int floor, RoomType type)
    {
        Number = number;
        PricePerNight = pricePerNight;
        IsAvailable = isAvailable;
        Floor = floor;
        Type = type;
    }
}