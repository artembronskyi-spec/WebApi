using Domain.Rooms;

namespace Application.Rooms.Services.Abstract;

public interface IRoomService
{
    Task<IReadOnlyList<Room>> GetRooms(CancellationToken cancellationToken);
    Task<Room?> GetRoom(Guid id, CancellationToken cancellationToken);
    Task<Room> Add(string number, decimal pricePerNight, int floor, RoomType type, CancellationToken cancellationToken);
    Task<Room?> Update(Guid id, string number, decimal pricePerNight, bool isAvailable, int floor, RoomType type, CancellationToken cancellationToken);
    Task<bool> Delete(Guid id, CancellationToken cancellationToken);
}