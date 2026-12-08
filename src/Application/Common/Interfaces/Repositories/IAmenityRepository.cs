using Domain.Amenities;
using LanguageExt;

namespace Application.Common.Interfaces.Repositories;

public interface IAmenityRepository
{
    Task<Amenity> AddAsync(Amenity amenity, CancellationToken cancellationToken);
    Task<Option<Amenity>> GetByNameAsync(string name, CancellationToken cancellationToken);
    Task<IReadOnlyList<Amenity>> GetByIdsAsync(IReadOnlyList<AmenityId> ids, CancellationToken cancellationToken);
}