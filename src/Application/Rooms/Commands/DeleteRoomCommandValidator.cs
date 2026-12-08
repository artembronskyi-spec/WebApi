using FluentValidation;

namespace Application.Rooms.Commands;

public class DeleteRoomCommandValidator : AbstractValidator<DeleteRoomCommand>
{
    public DeleteRoomCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotNull();

        RuleFor(x => x.Id.Value)
            .NotEmpty()
            .When(x => x.Id is not null);
    }
}