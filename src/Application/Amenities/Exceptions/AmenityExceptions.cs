using Domain.Amenities;

namespace Application.Amenities.Exceptions;

public abstract class AmenityException(AmenityId id, string message, Exception? innerException = null)
    : Exception(message, innerException)
{
    public AmenityId AmenityId { get; } = id;
}

public class AmenityAlreadyExistsException(AmenityId id)
    : AmenityException(id, $"Amenity already exists under id {id}");

public class AmenityNotFoundException(AmenityId id)
    : AmenityException(id, $"Amenity under id {id} not found");

public class AmenityUnhandledException(AmenityId id, Exception innerException)
    : AmenityException(id, "Unexpected error occurred", innerException);