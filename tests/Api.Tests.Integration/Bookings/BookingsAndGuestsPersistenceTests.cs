using Domain.Bookings;
using Domain.Guests;
using Domain.Rooms;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data.Bookings;
using Tests.Data.Guests;
using Tests.Data.Rooms;
using Xunit;

namespace Api.Tests.Integration.Bookings;

public class BookingsAndGuestsPersistenceTests : BaseIntegrationTest, IAsyncLifetime
{
    private readonly Room _testRoom;
    private readonly Guest _testGuest;

    public BookingsAndGuestsPersistenceTests(IntegrationTestWebFactory factory) : base(factory)
    {
        _testRoom = RoomsTestData.FirstTestRoom();
        _testGuest = GuestsTestData.FirstTestGuest();
    }

    public async Task InitializeAsync()
    {
        await Context.Rooms.AddAsync(_testRoom);
        await Context.Guests.AddAsync(_testGuest);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    public async Task DisposeAsync()
    {
        Context.Bookings.RemoveRange(Context.Bookings);
        Context.RoomImages.RemoveRange(Context.RoomImages);
        Context.RoomAmenities.RemoveRange(Context.RoomAmenities);
        Context.Rooms.RemoveRange(Context.Rooms);
        Context.Amenities.RemoveRange(Context.Amenities);
        Context.Guests.RemoveRange(Context.Guests);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    [Fact]
    public async Task ShouldPersistBookingWithRoomAndGuestRelations()
    {
        // Arrange
        var booking = BookingsTestData.FirstTestBooking(_testRoom.Id, _testGuest.Id);

        // Act
        await Context.Bookings.AddAsync(booking);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();

        // Assert
        var dbBooking = await Context.Bookings
            .Include(x => x.Room)
            .Include(x => x.Guest)
            .FirstOrDefaultAsync(x => x.Id == booking.Id);

        dbBooking.Should().NotBeNull();
        dbBooking!.RoomId.Should().Be(_testRoom.Id);
        dbBooking.GuestId.Should().Be(_testGuest.Id);
        dbBooking.TotalPrice.Should().Be(4500m);
        dbBooking.Status.Should().Be(BookingStatus.Pending);
        dbBooking.Room.Should().NotBeNull();
        dbBooking.Room!.Number.Should().Be(_testRoom.Number);
        dbBooking.Guest.Should().NotBeNull();
        dbBooking.Guest!.Email.Should().Be(_testGuest.Email);
    }

    [Fact]
    public async Task ShouldUpdateBookingStatusAndSetUpdatedAt()
    {
        // Arrange
        var booking = BookingsTestData.FirstTestBooking(_testRoom.Id, _testGuest.Id);
        await Context.Bookings.AddAsync(booking);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();

        var nextStatus = Enum.GetValues<BookingStatus>().First(s => s != BookingStatus.Pending);

        // Act
        var dbBooking = await Context.Bookings.SingleAsync(x => x.Id == booking.Id);
        dbBooking.UpdateStatus(nextStatus);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();

        // Assert
        var updatedBooking = await Context.Bookings.SingleAsync(x => x.Id == booking.Id);
        updatedBooking.Status.Should().Be(nextStatus);
        updatedBooking.UpdatedAt.Should().NotBeNull();
    }

    [Fact]
    public async Task ShouldFailWhenGuestDoesNotExist()
    {
        // Arrange
        var invalidBooking = BookingsTestData.FirstTestBooking(_testRoom.Id, GuestId.New());

        // Act
        await Context.Bookings.AddAsync(invalidBooking);
        var act = async () => await Context.SaveChangesAsync();

        // Assert
        await act.Should().ThrowAsync<DbUpdateException>();
        Context.ChangeTracker.Clear();
    }

    [Fact]
    public async Task ShouldRestrictDeletingGuestWithExistingBookings()
    {
        // Arrange
        var booking = BookingsTestData.FirstTestBooking(_testRoom.Id, _testGuest.Id);
        await Context.Bookings.AddAsync(booking);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();

        var guestToDelete = await Context.Guests.SingleAsync(x => x.Id == _testGuest.Id);

        // Act
        Context.Guests.Remove(guestToDelete);
        var act = async () => await Context.SaveChangesAsync();

        // Assert
        await act.Should().ThrowAsync<DbUpdateException>();
        Context.ChangeTracker.Clear();
    }
}