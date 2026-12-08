using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces.Services;
using Application.Rooms.Exceptions;
using Domain.Amenities;
using Domain.Rooms;
using LanguageExt;
using MediatR;

namespace Application.Rooms.Commands;

public record CreateRoomCommand : IRequest<Either<RoomException, Room>>
{
    public required string Number { get; init; }
    public required string Description { get; init; }
    public required decimal PricePerNight { get; init; }
    public required int Floor { get; init; }
    public required RoomType Type { get; init; }
    public required IReadOnlyList<Guid> AmenityIds { get; init; }
    public RoomAttributes? Attributes { get; init; }
}

public class CreateRoomCommandHandler(
    IRoomRepository roomRepository,
    IAmenityRepository amenityRepository,
    IEmailSendingService emailSendingService)
    : IRequestHandler<CreateRoomCommand, Either<RoomException, Room>>
{
    public async Task<Either<RoomException, Room>> Handle(
        CreateRoomCommand request,
        CancellationToken cancellationToken)
    {
        var existingRoom = await roomRepository.GetByNumberAsync(request.Number, cancellationToken);

        return await existingRoom.MatchAsync(
            Some: r => Either<RoomException, Room>.Left(new RoomAlreadyExistsException(r.Id)),
            None: () => ValidateAmenitiesAndCreate(request, cancellationToken));
    }

    private async Task<Either<RoomException, Room>> ValidateAmenitiesAndCreate(
        CreateRoomCommand request,
        CancellationToken cancellationToken)
    {
        var requestedIds = request.AmenityIds.Distinct().Select(id => new AmenityId(id)).ToList();
        var foundAmenities = await amenityRepository.GetByIdsAsync(requestedIds, cancellationToken);

        var foundIds = foundAmenities.Select(a => a.Id).ToHashSet();
        var missingIds = requestedIds.Where(id => !foundIds.Contains(id)).ToList();

        if (missingIds.Count > 0)
        {
            return Either<RoomException, Room>.Left(
                new RoomAmenitiesNotFoundException(RoomId.Empty(), missingIds));
        }

        try
        {
            var roomId = RoomId.New();
            var room = Room.New(
                roomId,
                request.Number,
                request.Description,
                request.PricePerNight,
                request.Floor,
                request.Type,
                request.Attributes);

            var createdRoom = await roomRepository.AddAsync(room, cancellationToken);

            var links = requestedIds
                .Select(amenityId => RoomAmenity.New(createdRoom.Id, amenityId))
                .ToList();

            await roomRepository.AddAmenitiesAsync(links, cancellationToken);
            await emailSendingService.SendRoomCreatedNotificationAsync(createdRoom.Number, cancellationToken);

            return Either<RoomException, Room>.Right(createdRoom);
        }
        catch (Exception exception)
        {
            return Either<RoomException, Room>.Left(
                new RoomUnhandledException(RoomId.Empty(), exception));
        }
    }
}