using Domain.Guests;
using Domain.Rooms;

namespace Domain.Bookings;

public class Booking
{
    public BookingId Id { get; }
    public RoomId RoomId { get; }
    public Room? Room { get; private set; }
    public GuestId GuestId { get; }
    public Guest? Guest { get; private set; }
    public DateTime CheckInDate { get; private set; }
    public DateTime CheckOutDate { get; private set; }
    public decimal TotalPrice { get; private set; }
    public BookingStatus Status { get; private set; }
    public DateTime CreatedAt { get; }
    public DateTime? UpdatedAt { get; private set; }

    private Booking(
        BookingId id,
        RoomId roomId,
        GuestId guestId,
        DateTime checkInDate,
        DateTime checkOutDate,
        decimal totalPrice,
        BookingStatus status,
        DateTime createdAt,
        DateTime? updatedAt)
    {
        Id = id;
        RoomId = roomId;
        GuestId = guestId;
        CheckInDate = checkInDate;
        CheckOutDate = checkOutDate;
        TotalPrice = totalPrice;
        Status = status;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
    }

    public static Booking New(
        BookingId id,
        RoomId roomId,
        GuestId guestId,
        DateTime checkInDate,
        DateTime checkOutDate,
        decimal totalPrice) =>
        new(id, roomId, guestId, checkInDate, checkOutDate, totalPrice, BookingStatus.Pending, DateTime.UtcNow, null);

    public void UpdateStatus(BookingStatus status)
    {
        Status = status;
        UpdatedAt = DateTime.UtcNow;
    }
}