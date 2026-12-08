using Domain.Bookings;
using Domain.Guests;
using Domain.Rooms;

namespace Tests.Data.Bookings;

public static class BookingsTestData
{
    public static Booking FirstTestBooking(RoomId roomId, GuestId guestId)
    {
        var checkIn = DateTime.UtcNow.Date.AddDays(1);
        var checkOut = DateTime.UtcNow.Date.AddDays(4);

        return Booking.New(
            BookingId.New(),
            roomId,
            guestId,
            checkIn,
            checkOut,
            4500m);
    }
}