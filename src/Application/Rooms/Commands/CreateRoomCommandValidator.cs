using FluentValidation;

namespace Application.Rooms.Commands;

public class CreateRoomCommandValidator : AbstractValidator<CreateRoomCommand>
{
    public CreateRoomCommandValidator()
    {
        RuleFor(x => x.Number)
            .NotEmpty()
            .MaximumLength(50);

        RuleFor(x => x.Description)
            .NotEmpty()
            .MaximumLength(500);

        RuleFor(x => x.PricePerNight)
            .InclusiveBetween(0.01m, 1_000_000m);

        RuleFor(x => x.Floor)
            .GreaterThan(0);

        RuleFor(x => x.Type)
            .IsInEnum();
    }
}