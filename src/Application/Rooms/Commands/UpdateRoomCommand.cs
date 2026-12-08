using Application.Common.Interfaces.Repositories;
using Application.Rooms.Exceptions;
using Domain.Rooms;
using LanguageExt;
using MediatR;

namespace Application.Rooms.Commands;

public record UpdateRoomCommand : IRequest<Either<RoomException, Room>>
{
    public required RoomId Id { get; init; }
    public required string Number { get; init; }
    public required string Description { get; init; }
    public required decimal PricePerNight { get; init; }
    public required bool IsAvailable { get; init; }
    public required int Floor { get; init; }
    public required RoomType Type { get; init; }
}

public class UpdateRoomCommandHandler(IRoomRepository roomRepository) 
    : IRequestHandler<UpdateRoomCommand, Either<RoomException, Room>>
{
    public async Task<Either<RoomException, Room>> Handle(UpdateRoomCommand request, CancellationToken cancellationToken)
    {

        var existingRoomOption = await roomRepository.GetByIdAsync(request.Id, cancellationToken);

        return await existingRoomOption.Match<Task<Either<RoomException, Room>>>(
            Some: async room => 
            {
                var roomWithNumberOption = await roomRepository.GetByNumberAsync(request.Number, cancellationToken);
                var numberAlreadyTaken = roomWithNumberOption.Match(
                    Some: roomWithNumber => roomWithNumber.Id != room.Id,
                    None: () => false);

                if (numberAlreadyTaken)
                {
                    var conflictingRoomId = roomWithNumberOption.Match(
                        Some: roomWithNumber => roomWithNumber.Id,
                        None: () => RoomId.Empty());
                    return new RoomAlreadyExistsException(conflictingRoomId);
                }

                room.UpdateDetails(
                    request.Number,
                    request.Description,
                    request.PricePerNight,
                    request.IsAvailable,
                    request.Floor,
                    request.Type);
                return await roomRepository.UpdateAsync(room, cancellationToken);
            },
            None: () => 
            {
                return Task.FromResult<Either<RoomException, Room>>(new RoomNotFoundException(request.Id));
            }
        );
    }
}