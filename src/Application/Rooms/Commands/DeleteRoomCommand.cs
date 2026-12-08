using Application.Common.Interfaces.Repositories;
using Application.Rooms.Exceptions;
using Domain.Rooms;
using LanguageExt;
using MediatR;

namespace Application.Rooms.Commands;

public record DeleteRoomCommand(RoomId Id) : IRequest<Either<RoomException, Room>>;

public class DeleteRoomCommandHandler(IRoomRepository roomRepository) 
    : IRequestHandler<DeleteRoomCommand, Either<RoomException, Room>>
{
    public async Task<Either<RoomException, Room>> Handle(DeleteRoomCommand request, CancellationToken cancellationToken)
    {
        var existingRoomOption = await roomRepository.GetByIdAsync(request.Id, cancellationToken);

        return await existingRoomOption.Match<Task<Either<RoomException, Room>>>(
            Some: async room => 
            {
                await roomRepository.DeleteAsync(room, cancellationToken);
                return room;
            },
            None: () => 
            {
                return Task.FromResult<Either<RoomException, Room>>(new RoomNotFoundException(request.Id));
            }
        );
    }
}