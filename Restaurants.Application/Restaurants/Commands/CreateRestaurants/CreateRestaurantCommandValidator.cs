using FluentValidation;
using Restaurants.Application.Restaurants.Dtos;


namespace Restaurants.Application.Restaurants.Commands.CreateRestaurants;

public class CreateRestaurantCommandValidator :AbstractValidator<CreateRestaurantCommand>
{
    private readonly List<string> vaildCategories = ["Italian", "Mexican", "Japanese", "American", "Indian"];
    public CreateRestaurantCommandValidator()
    {
        RuleFor(dto => dto.Name)
            .Length(3, 100);

        RuleFor(dto => dto.Category)
            .Must(vaildCategories.Contains)
            .WithMessage("Invalid Category , Please Choose From The Valid Categories");

        RuleFor(dto => dto.ContactEmail)
            .EmailAddress()
            .WithMessage("Please provide a valid email address");

        RuleFor(dto => dto.PostalCode)
            .Matches(@"^\d{2}-\d{3}$")
            .WithMessage("Please provide a valid postal code (XX-XXX).");
    }
}
