using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Domain.Rooms;
using Microsoft.EntityFrameworkCore;
using LanguageExt;
using Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore.Storage;

namespace Infrastructure.Persistence.Repositories;

public class RoomRepository(ApplicationDbContext context) : IRoomRepository, IRoomQueries
{
    public async Task<IReadOnlyList<Room>> GetAllAsync(CancellationToken cancellationToken)
    {
        // Додано AsNoTracking() для оптимізації читання
        return await context.Rooms.AsNoTracking().ToListAsync(cancellationToken);
    }

    public async Task<Option<Room>> GetByIdAsync(RoomId id, CancellationToken cancellationToken)
{
    var entity = await context.Rooms.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    return entity ?? Option<Room>.None;
}

    public async Task<Option<Room>> GetByNumberAsync(string number, CancellationToken cancellationToken)
{
    var entity = await context.Rooms.FirstOrDefaultAsync(x => x.Number.ToLower() == number.ToLower(), cancellationToken);
    return entity ?? Option<Room>.None;
}

    public async Task<Room> AddAsync(Room room, CancellationToken cancellationToken)
    {
        await context.Rooms.AddAsync(room, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return room;
    }

    public async Task<Room> UpdateAsync(Room room, CancellationToken cancellationToken)
    {
        context.Rooms.Update(room);
        await context.SaveChangesAsync(cancellationToken);
        return room;
    }

    public async Task<Room> DeleteAsync(Room room, CancellationToken cancellationToken)
    {
        context.Rooms.Remove(room);
        await context.SaveChangesAsync(cancellationToken);
        return room;
    }

    public async Task<RoomImage> AddImageAsync(RoomImage image, CancellationToken cancellationToken)
    {
        await context.RoomImages.AddAsync(image, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return image;
    }

    public async Task AddAmenitiesAsync(IReadOnlyList<RoomAmenity> roomAmenities, CancellationToken cancellationToken)
    {
        await context.RoomAmenities.AddRangeAsync(roomAmenities, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoveAmenitiesAsync(IReadOnlyList<RoomAmenity> roomAmenities, CancellationToken cancellationToken)
    {
        context.RoomAmenities.RemoveRange(roomAmenities);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<IApplicationTransaction> BeginTransactionAsync(CancellationToken cancellationToken)
    {
        var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        return new EfApplicationTransaction(transaction);
    }

    private sealed class EfApplicationTransaction(IDbContextTransaction transaction)
        : IApplicationTransaction
    {
        public Task CommitAsync(CancellationToken cancellationToken) =>
            transaction.CommitAsync(cancellationToken);

        public Task RollbackAsync(CancellationToken cancellationToken) =>
            transaction.RollbackAsync(cancellationToken);

        public ValueTask DisposeAsync() =>
            transaction.DisposeAsync();
    }
}