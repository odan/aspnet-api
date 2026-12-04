namespace Demo.Tests.Endpoints.Users;

using System.Net.Http.Json;

using Demo.Application.Users.UpdateUser;

using Microsoft.Extensions.DependencyInjection;

using SqlKata.Execution;

public class UpdateUserEndpointTests : IClassFixture<ApplicationFactory<Program>>
{
    private readonly ApplicationFactory<Program> _factory;

    public UpdateUserEndpointTests(ApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task TestUpdateUser()
    {
        _factory.Database.ClearTables();
        InsertUser();

        var request = new UpdateUserRequest
        {
            FirstName = "Jane",
            LastName = "Smith",
            DateOfBirth = new DateTime(1990, 5, 12)
        }.ToJsonContent();

        var response = await _factory.CreateApiClient().PutAsync("/api/users/1", request);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<QueryFactory>();
        var firstName = db.Query("users")
            .Where("id", 1)
            .Select("first_name")
            .First<string>();
        var lastName = db.Query("users")
            .Where("id", 1)
            .Select("last_name")
            .First<string>();
        var dateOfBirth = db.Query("users")
            .Where("id", 1)
            .SelectRaw("date_of_birth::text")
            .First<string>();

        firstName.Should().Be("Jane");
        lastName.Should().Be("Smith");
        dateOfBirth.Should().Be("1990-05-12");
    }

    private void InsertUser()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<QueryFactory>();

        db.Query("users").Insert(new
        {
            username = "jane",
            email = "jane@example.com",
            first_name = "Jane",
            last_name = "Doe",
            date_of_birth = new DateTime(1990, 5, 12)
        });
    }
}
