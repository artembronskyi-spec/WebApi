using Domain.Amenities;
using Domain.Rooms;

namespace Application.Rooms.Exceptions;

public abstract class RoomException(RoomId roomId, string message, Exception? innerException = null)
    : Exception(message, innerException)
{
    public RoomId RoomId { get; } = roomId;
}

public class RoomAlreadyExistsException(RoomId roomId)
    : RoomException(roomId, $"Room already exists under id {roomId}");

public class RoomNotFoundException(RoomId roomId)
    : RoomException(roomId, $"Room not found under id {roomId}");

public class RoomAmenitiesNotFoundException(RoomId roomId, IReadOnlyList<AmenityId> missingAmenityIds)
    : RoomException(roomId, $"Amenities not found: {string.Join(", ", missingAmenityIds)}")
{
    public IReadOnlyList<AmenityId> MissingAmenityIds { get; } = missingAmenityIds;
}

public class RoomUnhandledException(RoomId roomId, Exception? innerException = null)
    : RoomException(roomId, $"Unhandled exception under id {roomId}", innerException);