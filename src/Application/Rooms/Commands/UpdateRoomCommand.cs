using Application.Common.Interfaces.Repositories;
using Application.Rooms.Exceptions;
using Domain.Amenities;
using Domain.Rooms;
using LanguageExt;
using MediatR;

namespace Application.Rooms.Commands;

public record UpdateRoomCommand : IRequest<Either<RoomException, Room>>
{
    public required Guid Id { get; init; }
    public required string Number { get; init; }
    public required string Description { get; init; }
    public required decimal PricePerNight { get; init; }
    public required bool IsAvailable { get; init; }
    public required int Floor { get; init; }
    public required RoomType Type { get; init; }
    public required IReadOnlyList<Guid> AmenityIds { get; init; }
    public RoomAttributes? Attributes { get; init; }
}

public class UpdateRoomCommandHandler(
    IRoomRepository roomRepository,
    IAmenityRepository amenityRepository)
    : IRequestHandler<UpdateRoomCommand, Either<RoomException, Room>>
{
    public async Task<Either<RoomException, Room>> Handle(
        UpdateRoomCommand request,
        CancellationToken cancellationToken)
    {
        var roomId = new RoomId(request.Id);

        await using var transaction = await roomRepository.BeginTransactionAsync(cancellationToken);

        try
        {
            var existingRoom = await roomRepository.GetByIdAsync(roomId, cancellationToken);

            var result = await existingRoom.MatchAsync(
                None: () => Task.FromResult(Either<RoomException, Room>.Left(new RoomNotFoundException(roomId))),
                Some: room => ValidateAndUpdate(room, request, cancellationToken));

            if (result.IsRight)
            {
                await transaction.CommitAsync(cancellationToken);
            }
            else
            {
                await transaction.RollbackAsync(cancellationToken);
            }

            return result;
        }
        catch (Exception exception)
        {
            await transaction.RollbackAsync(cancellationToken);
            return Either<RoomException, Room>.Left(new RoomUnhandledException(roomId, exception));
        }
    }

    private async Task<Either<RoomException, Room>> ValidateAndUpdate(
        Room room,
        UpdateRoomCommand request,
        CancellationToken cancellationToken)
    {
        var roomWithSameNumber = await roomRepository.GetByNumberAsync(request.Number, cancellationToken);

        var isNumberConflict = roomWithSameNumber.Match(
            Some: other => other.Id != room.Id,
            None: () => false);

        if (isNumberConflict)
        {
            return Either<RoomException, Room>.Left(new RoomAlreadyExistsException(room.Id));
        }

        var requestedIds = request.AmenityIds.Distinct().Select(id => new AmenityId(id)).ToList();
        var foundAmenities = await amenityRepository.GetByIdsAsync(requestedIds, cancellationToken);

        var foundIds = foundAmenities.Select(a => a.Id).ToHashSet();
        var missingIds = requestedIds.Where(id => !foundIds.Contains(id)).ToList();

        if (missingIds.Count > 0)
        {
            return Either<RoomException, Room>.Left(
                new RoomAmenitiesNotFoundException(room.Id, missingIds));
        }

        room.UpdateDetails(
            request.Number,
            request.Description,
            request.PricePerNight,
            request.IsAvailable,
            request.Floor,
            request.Type,
            request.Attributes);

        var updatedRoom = await roomRepository.UpdateAsync(room, cancellationToken);

        var currentAmenityIds = room.Amenities.Select(a => a.AmenityId).ToHashSet();
        var targetAmenityIds = requestedIds.ToHashSet();

        var toRemove = room.Amenities
            .Where(a => !targetAmenityIds.Contains(a.AmenityId))
            .ToList();

        var toAdd = targetAmenityIds
            .Where(id => !currentAmenityIds.Contains(id))
            .Select(id => RoomAmenity.New(room.Id, id))
            .ToList();

        if (toRemove.Count > 0)
        {
            await roomRepository.RemoveAmenitiesAsync(toRemove, cancellationToken);
        }

        if (toAdd.Count > 0)
        {
            await roomRepository.AddAmenitiesAsync(toAdd, cancellationToken);
        }

        return Either<RoomException, Room>.Right(updatedRoom);
    }
}