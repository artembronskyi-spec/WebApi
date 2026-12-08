using FluentValidation;

namespace Application.Rooms.Commands;

public class CreateRoomCommandValidator : AbstractValidator<CreateRoomCommand>
{
    public CreateRoomCommandValidator()
    {
        RuleFor(x => x.Number)
            .NotEmpty()
            .MinimumLength(3)
            .MaximumLength(255);

        RuleFor(x => x.Description)
            .NotEmpty()
            .MinimumLength(3)
            .MaximumLength(500);

        RuleFor(x => x.PricePerNight)
            .GreaterThan(0);

        RuleFor(x => x.Floor)
            .GreaterThan(0);

        RuleFor(x => x.Type)
            .IsInEnum();

        RuleForEach(x => x.AmenityIds)
            .NotEmpty();
    }
}