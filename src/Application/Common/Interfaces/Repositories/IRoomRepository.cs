using Domain.Rooms;
using LanguageExt;

namespace Application.Common.Interfaces.Repositories;

public interface IRoomRepository
{
    Task<Room> AddAsync(Room room, CancellationToken cancellationToken);
    Task<Room> UpdateAsync(Room room, CancellationToken cancellationToken);
    Task<Room> DeleteAsync(Room room, CancellationToken cancellationToken);
    Task<Option<Room>> GetByIdAsync(RoomId id, CancellationToken cancellationToken);
    Task<Option<Room>> GetByNumberAsync(string number, CancellationToken cancellationToken);
    Task<RoomImage> AddImageAsync(RoomImage image, CancellationToken cancellationToken);
    Task AddAmenitiesAsync(IReadOnlyList<RoomAmenity> roomAmenities, CancellationToken cancellationToken);
    Task RemoveAmenitiesAsync(IReadOnlyList<RoomAmenity> roomAmenities, CancellationToken cancellationToken);
    Task<IApplicationTransaction> BeginTransactionAsync(CancellationToken cancellationToken);
}