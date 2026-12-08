using Domain.Bookings;

namespace Domain.Guests;

public class Guest
{
    public GuestId Id { get; }
    public string FullName { get; private set; }
    public string Email { get; private set; }
    public string Phone { get; private set; }
    public DateTime CreatedAt { get; }

    public ICollection<Booking> Bookings { get; private set; } = [];

    private Guest(GuestId id, string fullName, string email, string phone, DateTime createdAt)
    {
        Id = id;
        FullName = fullName;
        Email = email;
        Phone = phone;
        CreatedAt = createdAt;
    }

    public static Guest New(GuestId id, string fullName, string email, string phone) =>
        new(id, fullName, email, phone, DateTime.UtcNow);
}