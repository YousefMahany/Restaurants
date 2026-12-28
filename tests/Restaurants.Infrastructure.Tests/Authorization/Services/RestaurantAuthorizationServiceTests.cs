using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Restaurants.Application.Users;
using Restaurants.Domain.Constants;
using Restaurants.Domain.Entities;
using Xunit;

namespace Restaurants.Infrastructure.Authorization.Services.Tests;

public class RestaurantAuthorizationServiceTests
{
    private const string OwnerId = "owner-1";

    [Theory]
    // the owner can update and delete
    [InlineData(OwnerId, UserRoles.Owner, ResourceOperation.Update, true)]
    [InlineData(OwnerId, UserRoles.Owner, ResourceOperation.Delete, true)]
    // another owner cannot, even with the same role
    [InlineData("owner-2", UserRoles.Owner, ResourceOperation.Update, false)]
    [InlineData("owner-2", UserRoles.Owner, ResourceOperation.Delete, false)]
    // an admin can delete, but not update
    [InlineData("admin-1", UserRoles.Admin, ResourceOperation.Delete, true)]
    [InlineData("admin-1", UserRoles.Admin, ResourceOperation.Update, false)]
    public void Authorize_AppliesOwnershipRules(
        string userId, string role, ResourceOperation operation, bool expected)
    {
        // arrange
        var userContext = new Mock<IUserContext>();
        userContext.Setup(u => u.GetCurrentUser())
            .Returns(new CurrentUser(userId, "user@test.com", [role], null, null));

        var service = new RestaurantAuthorizationService(
            NullLogger<RestaurantAuthorizationService>.Instance, userContext.Object);

        var restaurant = new Restaurant { Name = "Test", OwnerId = OwnerId };

        // act
        var result = service.Authorize(restaurant, operation);

        // assert
        result.Should().Be(expected);
    }
}