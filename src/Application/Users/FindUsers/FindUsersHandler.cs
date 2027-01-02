namespace Demo.Application.Users.FindUser;

public static class FindUsersHandler
{
    public static async Task<FindUsersResponse> Handle(
        FindUsersRepository repository,
        string? username = null,
        string? email = null,
        string? firstName = null,
        string? lastName = null,
        CancellationToken cancellationToken = default)
    {
        var users = await repository.FindUsers(username, email, firstName, lastName, cancellationToken);

        // Custom logic
        // ...

        return new FindUsersResponse
        {
            Users = users.Select(user => new FindUsersItem
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
            }).ToList()
        };
    }
}
