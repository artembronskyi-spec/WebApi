using Domain.Amenities;
using LanguageExt;

namespace Application.Common.Interfaces.Queries;

public interface IAmenityQueries
{
    Task<IReadOnlyList<Amenity>> GetAllAsync(CancellationToken cancellationToken);
    Task<Option<Amenity>> GetByIdAsync(AmenityId id, CancellationToken cancellationToken);
}