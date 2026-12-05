using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Domain.Rooms;
using Microsoft.EntityFrameworkCore;
using LanguageExt;

namespace Infrastructure.Persistence.Repositories;

public class RoomRepository(ApplicationDbContext context) : IRoomRepository, IRoomQueries
{
    public async Task<IReadOnlyList<Room>> GetAll(CancellationToken cancellationToken)
    {
        // Додано AsNoTracking() для оптимізації читання
        return await context.Rooms.AsNoTracking().ToListAsync(cancellationToken);
    }

    public async Task<Option<Room>> GetById(RoomId id, CancellationToken cancellationToken)
{
    var entity = await context.Rooms.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    return entity ?? Option<Room>.None;
}

    public async Task<Option<Room>> GetByNumber(string number, CancellationToken cancellationToken)
{
    var entity = await context.Rooms.FirstOrDefaultAsync(x => x.Number.ToLower() == number.ToLower(), cancellationToken);
    return entity ?? Option<Room>.None;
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