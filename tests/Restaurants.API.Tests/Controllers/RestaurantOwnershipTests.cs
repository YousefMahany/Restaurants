using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Encodings.Web;
using FluentAssertions;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Repositories;
using Restaurants.Infrastructure.Seeder;
using Xunit;

namespace Restaurants.API.Tests.Controllers;

// Authenticates as whoever the X-Test-User header says. No header = anonymous.
internal class TestAuthHandler(IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory logger, UrlEncoder encoder)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    public const string SchemeName = "Test";
    public const string UserHeader = "X-Test-User";

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.TryGetValue(UserHeader, out var userId))
            return Task.FromResult(AuthenticateResult.NoResult());

        var identity = new ClaimsIdentity(
        [
            new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
            new Claim(ClaimTypes.Email, "user@test.com"),
            new Claim(ClaimTypes.Role, "Owner")
        ], SchemeName);

        var ticket = new AuthenticationTicket(new ClaimsPrincipal(identity), SchemeName);
        return Task.FromResult(AuthenticateResult.Success(ticket));
    }
}

public class RestaurantOwnershipTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly Mock<IRestaurantsRepository> _repository = new();

    public RestaurantOwnershipTests(WebApplicationFactory<Program> factory)
    {
        _repository.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(() => new Restaurant { Id = 1, Name = "Test", OwnerId = "owner-1" });

        _factory = factory.WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
        {
            services.AddAuthentication(o =>
            {
                o.DefaultAuthenticateScheme = TestAuthHandler.SchemeName;
                o.DefaultChallengeScheme = TestAuthHandler.SchemeName;
                o.DefaultForbidScheme = TestAuthHandler.SchemeName;
            })
                .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>(TestAuthHandler.SchemeName, _ => { });

            services.Replace(ServiceDescriptor.Scoped<IRestaurantsRepository>(_ => _repository.Object));
            services.Replace(ServiceDescriptor.Scoped<IRestaurantSeeder>(_ => Mock.Of<IRestaurantSeeder>(
                s => s.Seed() == Task.CompletedTask)));
        }));
    }

    private HttpClient CreateClient(string? userId)
    {
        var client = _factory.CreateClient();
        if (userId is not null)
            client.DefaultRequestHeaders.Add(TestAuthHandler.UserHeader, userId);
        return client;
    }

    [Theory]
    [InlineData("owner-1", HttpStatusCode.NoContent)]
    [InlineData("owner-2", HttpStatusCode.Forbidden)]
    [InlineData(null, HttpStatusCode.Unauthorized)]
    public async Task Update_EnforcesOwnership(string? userId, HttpStatusCode expected)
    {
        var client = CreateClient(userId);

        var response = await client.PatchAsJsonAsync("/api/restaurants/1",
            new { Name = "New name", Description = "New description", HasDelivery = true });

        response.StatusCode.Should().Be(expected);
        _repository.Verify(r => r.SaveChanged(),
            expected == HttpStatusCode.NoContent ? Times.Once() : Times.Never());
    }

    [Theory]
    [InlineData("owner-1", HttpStatusCode.NoContent)]
    [InlineData("owner-2", HttpStatusCode.Forbidden)]
    [InlineData(null, HttpStatusCode.Unauthorized)]
    public async Task Delete_EnforcesOwnership(string? userId, HttpStatusCode expected)
    {
        var client = CreateClient(userId);

        var response = await client.DeleteAsync("/api/restaurants/1");

        response.StatusCode.Should().Be(expected);
        _repository.Verify(r => r.Delete(It.IsAny<Restaurant>()),
            expected == HttpStatusCode.NoContent ? Times.Once() : Times.Never());
    }
}