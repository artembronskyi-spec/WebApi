using Domain.Rooms;

namespace Application.Common.Interfaces;

public interface IRoomRepository
{
    Task<IReadOnlyList<Room>> GetAll(CancellationToken cancellationToken);
    Task<Room?> GetById(Guid id, CancellationToken cancellationToken);
    Task<Room?> GetByNumber(string number, CancellationToken cancellationToken);
    Task<Room> Add(Room room, CancellationToken cancellationToken);
    Task<Room> Update(Room room, CancellationToken cancellationToken);
    Task Delete(Room room, CancellationToken cancellationToken);
}