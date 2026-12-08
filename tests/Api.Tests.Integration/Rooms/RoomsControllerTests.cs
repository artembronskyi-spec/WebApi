using System.Net;
using System.Net.Http.Json;
using Api.Dtos;
using Domain.Rooms;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data.Rooms;
using Xunit;

namespace Api.Tests.Integration.Rooms;

public class RoomsControllerTests : BaseIntegrationTest, IAsyncLifetime
{
    private readonly Room _firstTestRoom;
    private readonly Room _secondTestRoom;
    private readonly Room _thirdTestRoom;

    private readonly string _createRoomRoute;
    private readonly string _updateRoomRoute;
    private readonly string _deleteRoomRoute;

    public RoomsControllerTests(IntegrationTestWebFactory factory) : base(factory)
    {
        _firstTestRoom = RoomsTestData.FirstTestRoom();
        _secondTestRoom = RoomsTestData.SecondTestRoom();
        _thirdTestRoom = RoomsTestData.ThirdTestRoom();

        _createRoomRoute = "rooms";
        _updateRoomRoute = $"rooms/{_secondTestRoom.Id}";
        _deleteRoomRoute = $"rooms/{_secondTestRoom.Id}";
    }

    public async Task InitializeAsync()
    {
        await Context.Rooms.AddAsync(_secondTestRoom);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    public async Task DisposeAsync()
    {
        Context.Rooms.RemoveRange(Context.Rooms);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    [Fact]
    public async Task ShouldCreateRoom()
    {
        // Arrange
        var request = new CreateRoomDto(
            Number: _firstTestRoom.Number,
            Description: _firstTestRoom.Description,
            PricePerNight: _firstTestRoom.PricePerNight,
            Floor: _firstTestRoom.Floor,
            Type: _firstTestRoom.Type);

        // Act
        var response = await Client.PostAsJsonAsync(_createRoomRoute, request);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        var responseDto = await response.Content.ReadFromJsonAsync<RoomDto>();
        responseDto.Should().NotBeNull();

        var dbRoom = await Context.Rooms.FirstOrDefaultAsync(x => x.Id == new RoomId(responseDto!.Id));
        dbRoom.Should().NotBeNull();
        dbRoom!.Number.Should().Be(_firstTestRoom.Number);
        dbRoom.PricePerNight.Should().Be(_firstTestRoom.PricePerNight);
        dbRoom.Floor.Should().Be(_firstTestRoom.Floor);
        dbRoom.Type.Should().Be(_firstTestRoom.Type);
    }

    [Fact]
    public async Task ShouldNotCreateRoomBecauseNumberAlreadyTaken()
    {
        // Arrange
        var request = new CreateRoomDto(
            Number: _secondTestRoom.Number,
            Description: _secondTestRoom.Description,
            PricePerNight: _firstTestRoom.PricePerNight,
            Floor: _firstTestRoom.Floor,
            Type: _firstTestRoom.Type);

        // Act
        var response = await Client.PostAsJsonAsync(_createRoomRoute, request);

        // Assert
        response.IsSuccessStatusCode.Should().BeFalse();
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);

        var dbRoom = await Context.Rooms.SingleAsync(x => x.Number == _secondTestRoom.Number);
        dbRoom.Id.Should().Be(_secondTestRoom.Id);
    }

    [Fact]
    public async Task ShouldNotCreateRoomBecauseRequestIsInvalid()
    {
        // Arrange
        var request = new CreateRoomDto(
            Number: string.Empty,
            Description: string.Empty,
            PricePerNight: -100m,
            Floor: 0,
            Type: _firstTestRoom.Type);

        // Act
        var response = await Client.PostAsJsonAsync(_createRoomRoute, request);

        // Assert
        response.IsSuccessStatusCode.Should().BeFalse();
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var count = await Context.Rooms.CountAsync();
        count.Should().Be(1);
    }

    [Fact]
    public async Task ShouldUpdateRoom()
    {
        // Arrange
        var request = new UpdateRoomDto(
            Number: _thirdTestRoom.Number,
            Description: _thirdTestRoom.Description,
            PricePerNight: _thirdTestRoom.PricePerNight,
            IsAvailable: false,
            Floor: _thirdTestRoom.Floor,
            Type: _thirdTestRoom.Type);

        // Act
        var response = await Client.PutAsJsonAsync(_updateRoomRoute, request);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        var responseDto = await response.Content.ReadFromJsonAsync<RoomDto>();
        responseDto.Should().NotBeNull();

        var dbRoom = await Context.Rooms.FirstOrDefaultAsync(x => x.Id == _secondTestRoom.Id);
        dbRoom.Should().NotBeNull();
        dbRoom!.Number.Should().Be(_thirdTestRoom.Number);
        dbRoom.PricePerNight.Should().Be(_thirdTestRoom.PricePerNight);
        dbRoom.IsAvailable.Should().BeFalse();
        dbRoom.Floor.Should().Be(_thirdTestRoom.Floor);
        dbRoom.Type.Should().Be(_thirdTestRoom.Type);
    }

    [Fact]
    public async Task ShouldNotUpdateRoomBecauseNotFound()
    {
        // Arrange
        var nonExistentRoute = $"rooms/{Guid.NewGuid()}";
        var request = new UpdateRoomDto(
            Number: _thirdTestRoom.Number,
            Description: _thirdTestRoom.Description,
            PricePerNight: _thirdTestRoom.PricePerNight,
            IsAvailable: true,
            Floor: _thirdTestRoom.Floor,
            Type: _thirdTestRoom.Type);

        // Act
        var response = await Client.PutAsJsonAsync(nonExistentRoute, request);

        // Assert
        response.IsSuccessStatusCode.Should().BeFalse();
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldDeleteRoom()
    {
        // Act
        var response = await Client.DeleteAsync(_deleteRoomRoute);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var exists = await Context.Rooms.AnyAsync(x => x.Id == _secondTestRoom.Id);
        exists.Should().BeFalse();
    }

    [Fact]
    public async Task ShouldNotDeleteRoomBecauseNotFound()
    {
        // Arrange
        var nonExistentRoute = $"rooms/{Guid.NewGuid()}";

        // Act
        var response = await Client.DeleteAsync(nonExistentRoute);

        // Assert
        response.IsSuccessStatusCode.Should().BeFalse();
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);

        var count = await Context.Rooms.CountAsync();
        count.Should().Be(1);
    }

    [Fact]
    public async Task ShouldNotUpdateRoomBecauseNumberAlreadyTaken()
    {
        // Arrange
        await Context.Rooms.AddAsync(_firstTestRoom);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();

        var request = new UpdateRoomDto(
            Number: _firstTestRoom.Number,
            Description: _firstTestRoom.Description,
            PricePerNight: _thirdTestRoom.PricePerNight,
            IsAvailable: false,
            Floor: _thirdTestRoom.Floor,
            Type: _thirdTestRoom.Type);

        // Act
        var response = await Client.PutAsJsonAsync(_updateRoomRoute, request);

        // Assert
        response.IsSuccessStatusCode.Should().BeFalse();
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);

        var firstDbRoom = await Context.Rooms.SingleAsync(x => x.Id == _firstTestRoom.Id);
        firstDbRoom.Number.Should().Be(_firstTestRoom.Number);

        var secondDbRoom = await Context.Rooms.SingleAsync(x => x.Id == _secondTestRoom.Id);
        secondDbRoom.Number.Should().Be(_secondTestRoom.Number);
    }
}