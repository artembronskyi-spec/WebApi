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
}