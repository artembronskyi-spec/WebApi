using Application.Common.Interfaces.Repositories;
using Domain.Amenities;
using LanguageExt;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class AmenityRepository(ApplicationDbContext context) : IAmenityRepository
{
    public async Task<Amenity> AddAsync(Amenity amenity, CancellationToken cancellationToken)
    {
        await context.Amenities.AddAsync(amenity, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return amenity;
    }

    public async Task<Option<Amenity>> GetByNameAsync(string name, CancellationToken cancellationToken)
    {
        var amenity = await context.Amenities
            .FirstOrDefaultAsync(a => a.Name.ToLower() == name.ToLower(), cancellationToken);

        return amenity ?? Option<Amenity>.None;
    }

    public async Task<IReadOnlyList<Amenity>> GetByIdsAsync(
        IReadOnlyList<AmenityId> ids,
        CancellationToken cancellationToken)
    {
        return await context.Amenities
            .Where(a => ids.Contains(a.Id))
            .ToListAsync(cancellationToken);
    }
}
