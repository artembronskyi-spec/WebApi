using Domain.Rooms;

namespace Tests.Data.Rooms;

public static class RoomsTestData
{
    public static Room FirstTestRoom() => Room.New(
        RoomId.New(),
        "101",
        "Standard room",
        1200m,
        1,
        RoomType.Standard);

    public static Room SecondTestRoom() => Room.New(
        RoomId.New(),
        "202",
        "Comfort room",
        2500m,
        2,
        RoomType.Comfort);

    public static Room ThirdTestRoom() => Room.New(
        RoomId.New(),
        "303",
        "Luxurious room",
        4000m,
        3,
        RoomType.luxurious);
}