using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces.Services;
using Application.Rooms.Exceptions;
using Domain.Rooms;
using LanguageExt;
using MediatR;

namespace Application.Rooms.Commands;

public record UploadRoomImageCommand : IRequest<Either<RoomException, RoomImage>>
{
    public required Guid RoomId { get; init; }
    public required string OriginalName { get; init; }
    public required Stream Content { get; init; }
}

public class UploadRoomImageCommandHandler(
    IRoomRepository roomRepository,
    IFileStorage fileStorage)
    : IRequestHandler<UploadRoomImageCommand, Either<RoomException, RoomImage>>
{
    public async Task<Either<RoomException, RoomImage>> Handle(
        UploadRoomImageCommand request,
        CancellationToken cancellationToken)
    {
        var roomId = new RoomId(request.RoomId);
        var existingRoom = await roomRepository.GetByIdAsync(roomId, cancellationToken);

        return await existingRoom.Match<Task<Either<RoomException, RoomImage>>>(
            None: () => Task.FromResult<Either<RoomException, RoomImage>>(new RoomNotFoundException(roomId)),
            Some: async room =>
            {
                try
                {
                    var image = RoomImage.New(
                        RoomImageId.New(),
                        request.OriginalName,
                        room.Id);
                    var extension = Path.GetExtension(request.OriginalName);
                    var storagePath = $"rooms/{room.Id.Value}/{image.Id.Value}{extension}";

                    await fileStorage.UploadAsync(request.Content, storagePath, cancellationToken);
                    var savedImage = await roomRepository.AddImageAsync(image, cancellationToken);

                    return savedImage;
                }
                catch (Exception exception)
                {
                    return new RoomUnhandledException(room.Id, exception);
                }
            });
    }
}