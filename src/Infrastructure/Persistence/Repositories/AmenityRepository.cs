using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Domain.Amenities;
using LanguageExt;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class AmenityRepository(ApplicationDbContext context) : IAmenityRepository, IAmenityQueries
{
    public async Task<IReadOnlyList<Amenity>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await context.Amenities
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<Option<Amenity>> GetByIdAsync(AmenityId id, CancellationToken cancellationToken)
    {
        var entity = await context.Amenities
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity ?? Option<Amenity>.None;
    }

    public async Task<Option<Amenity>> GetByNameAsync(string name, CancellationToken cancellationToken)
    {
        var entity = await context.Amenities
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Name.ToLower() == name.ToLower(), cancellationToken);

        return entity ?? Option<Amenity>.None;
    }

    public async Task<IReadOnlyList<Amenity>> GetByIdsAsync(
        IReadOnlyList<AmenityId> ids,
        CancellationToken cancellationToken)
    {
        return await context.Amenities
            .Where(x => ids.Contains(x.Id))
            .ToListAsync(cancellationToken);
    }

    public async Task<Amenity> AddAsync(Amenity amenity, CancellationToken cancellationToken)
    {
        await context.Amenities.AddAsync(amenity, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return amenity;
    }
}