using Application.Common.Interfaces;
using Application.Rooms.Services.Abstract;
using Domain.Rooms;

namespace Application.Rooms.Services.Implementation;

public class RoomService(IRoomRepository roomRepository) : IRoomService
{
    public async Task<IReadOnlyList<Room>> GetRooms(CancellationToken cancellationToken)
    {
        return await roomRepository.GetAll(cancellationToken);
    }

    public async Task<Room?> GetRoom(Guid id, CancellationToken cancellationToken)
    {
        return await roomRepository.GetById(id, cancellationToken);
    }

    public async Task<Room> Add(string number, decimal pricePerNight, int floor, RoomType type, CancellationToken cancellationToken)
    {
        var existingRoom = await roomRepository.GetByNumber(number, cancellationToken);
        if (existingRoom is not null)
        {
            throw new ArgumentException($"Room with number '{number}' already exists.");
        }

        var room = Room.New(number, pricePerNight, floor, type);
        return await roomRepository.Add(room, cancellationToken);
    }

    public async Task<Room?> Update(Guid id, string number, decimal pricePerNight, bool isAvailable, int floor, RoomType type, CancellationToken cancellationToken)
    {
        var room = await roomRepository.GetById(id, cancellationToken);
        if (room is null)
        {
            return null;
        }

        var roomWithSameNumber = await roomRepository.GetByNumber(number, cancellationToken);
        if (roomWithSameNumber is not null && roomWithSameNumber.Id != id)
        {
            throw new ArgumentException($"Room with number '{number}' already exists.");
        }

        room.UpdateDetails(number, pricePerNight, isAvailable, floor, type);
        return await roomRepository.Update(room, cancellationToken);
    }

    public async Task<bool> Delete(Guid id, CancellationToken cancellationToken)
    {
        var room = await roomRepository.GetById(id, cancellationToken);
        if (room is null)
        {
            return false;
        }

        await roomRepository.Delete(room, cancellationToken);
        return true;
    }
}