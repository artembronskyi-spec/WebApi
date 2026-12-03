using Application.Common.Interfaces;
using Domain.Rooms;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class RoomRepository(ApplicationDbContext context) : IRoomRepository
{
    public async Task<IReadOnlyList<Room>> GetAll(CancellationToken cancellationToken)
    {
        return await context.Rooms.ToListAsync(cancellationToken);
    }

    public async Task<Room?> GetById(Guid id, CancellationToken cancellationToken)
    {
        return await context.Rooms.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<Room?> GetByNumber(string number, CancellationToken cancellationToken)
    {
        return await context.Rooms.FirstOrDefaultAsync(x => x.Number.ToLower() == number.ToLower(), cancellationToken);
    }

    public async Task<Room> Add(Room room, CancellationToken cancellationToken)
    {
        await context.Rooms.AddAsync(room, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return room;
    }

    public async Task<Room> Update(Room room, CancellationToken cancellationToken)
    {
        context.Rooms.Update(room);
        await context.SaveChangesAsync(cancellationToken);
        return room;
    }

    public async Task Delete(Room room, CancellationToken cancellationToken)
    {
        context.Rooms.Remove(room);
        await context.SaveChangesAsync(cancellationToken);
    }
}