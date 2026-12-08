using System.Net;
using System.Net.Http.Json;
using Api.Dtos;
using Domain.Amenities;
using Domain.Rooms;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data.Amenities;
using Tests.Data.Rooms;
using Xunit;

namespace Api.Tests.Integration.Amenities;

public class AmenitiesControllerTests : BaseIntegrationTest, IAsyncLifetime
{
    private readonly Amenity _firstTestAmenity;
    private readonly Amenity _secondTestAmenity;
    private readonly Room _firstTestRoom;

    private const string BaseRoute = "amenities";

    public AmenitiesControllerTests(IntegrationTestWebFactory factory) : base(factory)
    {
        _firstTestAmenity = AmenitiesTestData.FirstTestAmenity();
        _secondTestAmenity = AmenitiesTestData.SecondTestAmenity();
        _firstTestRoom = RoomsTestData.FirstTestRoom();
    }

    public async Task InitializeAsync()
    {
        await Context.Amenities.AddAsync(_firstTestAmenity);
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
    public async Task ShouldGetAllAmenities()
    {
        // Act
        var response = await Client.GetAsync(BaseRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var amenities = await response.Content.ReadFromJsonAsync<List<AmenityDto>>();
        amenities.Should().NotBeNull();
        amenities!.Should().ContainSingle(x => x.Id == _firstTestAmenity.Id.Value && x.Name == _firstTestAmenity.Name);
    }

    [Fact]
    public async Task ShouldGetAmenityById()
    {
        // Act
        var response = await Client.GetAsync($"{BaseRoute}/{_firstTestAmenity.Id.Value}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var amenity = await response.Content.ReadFromJsonAsync<AmenityDto>();
        amenity.Should().NotBeNull();
        amenity!.Id.Should().Be(_firstTestAmenity.Id.Value);
        amenity.Name.Should().Be(_firstTestAmenity.Name);
    }

    [Fact]
    public async Task ShouldReturnNotFoundWhenAmenityDoesNotExist()
    {
        // Act
        var response = await Client.GetAsync($"{BaseRoute}/{Guid.NewGuid()}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldCreateAmenity()
    {
        // Arrange
        var request = new CreateAmenityDto(_secondTestAmenity.Name);

        // Act
        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        var created = await response.Content.ReadFromJsonAsync<AmenityDto>();
        created.Should().NotBeNull();
        created!.Name.Should().Be(_secondTestAmenity.Name);

        var dbAmenity = await Context.Amenities.FirstOrDefaultAsync(x => x.Id == new AmenityId(created.Id));
        dbAmenity.Should().NotBeNull();
        dbAmenity!.Name.Should().Be(_secondTestAmenity.Name);
    }

    [Fact]
    public async Task ShouldNotCreateAmenityBecauseNameAlreadyExists()
    {
        // Arrange
        var request = new CreateAmenityDto(_firstTestAmenity.Name);

        // Act
        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);

        var count = await Context.Amenities.CountAsync();
        count.Should().Be(1);
    }

    [Fact]
    public async Task ShouldNotCreateAmenityBecauseRequestIsInvalid()
    {
        // Arrange
        var request = new CreateAmenityDto(string.Empty);

        // Act
        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var count = await Context.Amenities.CountAsync();
        count.Should().Be(1);
    }

    [Fact]
    public async Task ShouldRestrictDeletingAmenityAssignedToRoom()
    {
        // Arrange
        await Context.Rooms.AddAsync(_firstTestRoom);
        var link = RoomAmenity.New(_firstTestRoom.Id, _firstTestAmenity.Id);
        await Context.RoomAmenities.AddAsync(link);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();

        var amenityToDelete = await Context.Amenities.SingleAsync(x => x.Id == _firstTestAmenity.Id);

        // Act
        Context.Amenities.Remove(amenityToDelete);
        var act = async () => await Context.SaveChangesAsync();

        // Assert
        await act.Should().ThrowAsync<DbUpdateException>();
        Context.ChangeTracker.Clear();
    }
}