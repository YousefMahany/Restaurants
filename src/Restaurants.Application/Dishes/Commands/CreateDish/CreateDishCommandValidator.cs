
using FluentValidation;

namespace Restaurants.Application.Dishes.Commands.CreateCommand;

public class CreateDishCommandValidator : AbstractValidator<CreateDishCommand>
{
    public CreateDishCommandValidator()
    {
        //RuleFor(x => x.Name)
        //    .NotEmpty().WithMessage("Name is required.")
        //    .MaximumLength(100).WithMessage("Name cannot exceed 100 characters.");
        //RuleFor(x => x.Description)
        //    .NotEmpty().WithMessage("Description is required.")
        //    .MaximumLength(500).WithMessage("Description cannot exceed 500 characters.");

        RuleFor(x => x.Price)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Price must be greater than zero.");

        RuleFor(x => x.KiloCalories)
            .GreaterThanOrEqualTo(0)
            .WithMessage("KiloCalories must be greater than or equal to zero.");
    }
}
