using System.Net.Http.Json;

using Demo.Application.Users.CreateUser;
using Demo.Application.Users.FindUser;

namespace Demo.Tests.Endpoints.Users;

public class FindUsersEndpointTests : IClassFixture<ApplicationFactory<Program>>
{
    private readonly ApplicationFactory<Program> _factory;

    public FindUsersEndpointTests(ApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task TestEmptyResult()
    {
        _factory.Database.ClearTables();

        var client = _factory.CreateApiClient();

        var response = await client.GetAsync("/api/users");
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var actual = await response.Content.ReadFromJsonAsync<FindUsersResponse>();
        actual.Should().BeEquivalentTo(new FindUsersResponse());
    }

    [Fact]
    public async Task TestFindUsers()
    {
        _factory.Database.ClearTables();

        _factory.Time.SetUtcNow(new DateTimeOffset(2023, 1, 1, 0, 0, 0, TimeSpan.Zero));

        var client = _factory.CreateApiClient();

        var content = new CreateUserRequest
        {
            Username = "john",
            Email = "john@example.com",
            Password = "securePassword123",
            FirstName = "John",
            LastName = "Doe",
            DateOfBirth = new DateTime(1982, 03, 28),
        }.ToJsonContent();
        await client.PostAsync("/api/users", content);

        var content2 = new CreateUserRequest
        {
            Username = "sally",
            Email = "sally@example.com",
            Password = "securePassword123",
            FirstName = "Sally",
            LastName = "Doe",
            DateOfBirth = new DateTime(1980, 01, 31),
        }.ToJsonContent();
        await client.PostAsync("/api/users", content2);

        var response = await client.GetAsync("/api/users");
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var actual = await response.Content.ReadFromJsonAsync<FindUsersResponse>();

        actual.Should().BeEquivalentTo(new FindUsersResponse
        {
            Users = [
                new() { Id = 1, Username = "john", Email = "john@example.com", FirstName = "John", LastName = "Doe" },
                new() { Id = 2, Username = "sally", Email = "sally@example.com", FirstName = "Sally", LastName = "Doe" },
            ]
        });
    }

    [Fact]
    public async Task TestApiKeyRequired()
    {
        var response = await _factory.CreateClient().GetAsync("/api/users");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}
