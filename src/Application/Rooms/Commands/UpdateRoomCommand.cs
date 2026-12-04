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

        var existingRoomOption = await roomRepository.GetById(request.Id, cancellationToken);

        return await existingRoomOption.Match<Task<Either<RoomException, Room>>>(
            Some: async room => 
            {
                room.UpdateDetails(request.Number, request.PricePerNight, request.IsAvailable, request.Floor, request.Type);
                return await roomRepository.Update(room, cancellationToken);
            },
            None: () => 
            {
                return Task.FromResult<Either<RoomException, Room>>(new RoomNotFoundException(request.Id));
            }
        );
    }
}