using Application.Common.Interfaces.Repositories;
using Application.Rooms.Exceptions;
using Domain.Rooms;
using MediatR;
using LanguageExt;

namespace Application.Rooms.Commands;

public record CreateRoomCommand : IRequest<Either<RoomException, Room>>
{
    public required string Number { get; init; }
    public required string Description { get; init; }
    public required decimal PricePerNight { get; init; }
    public required int Floor { get; init; }
    public required RoomType Type { get; init; }
}

public class CreateRoomCommandHandler(IRoomRepository roomRepository) 
    : IRequestHandler<CreateRoomCommand, Either<RoomException, Room>> // Виправлено інтерфейс
{
    public async Task<Either<RoomException, Room>> Handle(CreateRoomCommand request, CancellationToken cancellationToken)
    {
        var existingRoom = await roomRepository.GetByNumberAsync(request.Number, cancellationToken);
        
   
        if (existingRoom.IsSome)
        {
            // Повертаємо помилку замість throw
            return new RoomAlreadyExistsException(RoomId.Empty());
        }

        var roomId = RoomId.New();
        var room = Room.New(
            roomId,
            request.Number,
            request.Description,
            request.PricePerNight,
            request.Floor,
            request.Type);
        
        return await roomRepository.AddAsync(room, cancellationToken);
    }
}