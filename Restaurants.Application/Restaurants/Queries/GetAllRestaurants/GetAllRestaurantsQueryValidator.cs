
using FluentValidation;
using Restaurants.Application.Restaurants.Dtos;

namespace Restaurants.Application.Restaurants.Queries.GetAllRestaurants;

public class GetAllRestaurantsQueryValidator:AbstractValidator<GetAllRestaurantsQuery>
{
    private int[] allowedPageSize = [ 5, 10, 15, 20];
    private string[] allowedSortByColumns = 
        [nameof(RestaurantDto.Name),
        nameof(RestaurantDto.Category),
        nameof(RestaurantDto.Description)];
    public GetAllRestaurantsQueryValidator()
    {
        RuleFor(x => x.PageNumber)
            .GreaterThanOrEqualTo(1);

        RuleFor(x => x.PageSize)
            .Must(x => allowedPageSize.Contains(x))
            .WithMessage($"Page Size must be in [ {string.Join(", ", allowedPageSize)}]");

        RuleFor(x => x.SortBy)
            .Must(x => allowedSortByColumns.Contains(x))
            .When(q=>q.SortBy != null)
            .WithMessage($"Sort By Is Optional ,Or Must Be In [ {string.Join(", ", allowedSortByColumns)}]");

    }
}
