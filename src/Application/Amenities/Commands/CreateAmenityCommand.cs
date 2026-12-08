using Application.Amenities.Exceptions;
using Application.Common.Interfaces.Repositories;
using Domain.Amenities;
using LanguageExt;
using MediatR;

namespace Application.Amenities.Commands;

public record CreateAmenityCommand : IRequest<Either<AmenityException, Amenity>>
{
    public required string Name { get; init; }
}

public class CreateAmenityCommandHandler(
    IAmenityRepository amenityRepository)
    : IRequestHandler<CreateAmenityCommand, Either<AmenityException, Amenity>>
{
    public async Task<Either<AmenityException, Amenity>> Handle(
        CreateAmenityCommand request,
        CancellationToken cancellationToken)
    {
        var existingAmenity = await amenityRepository.GetByNameAsync(request.Name, cancellationToken);

        return await existingAmenity.MatchAsync(
            Some: a => Either<AmenityException, Amenity>.Left(new AmenityAlreadyExistsException(a.Id)),
            None: () => CreateEntity(request.Name, cancellationToken));
    }

    private async Task<Either<AmenityException, Amenity>> CreateEntity(
        string name,
        CancellationToken cancellationToken)
    {
        try
        {
            var entity = Amenity.New(AmenityId.New(), name);
            var created = await amenityRepository.AddAsync(entity, cancellationToken);
            return Either<AmenityException, Amenity>.Right(created);
        }
        catch (Exception exception)
        {
            return Either<AmenityException, Amenity>.Left(
                new AmenityUnhandledException(AmenityId.Empty(), exception));
        }
    }
}