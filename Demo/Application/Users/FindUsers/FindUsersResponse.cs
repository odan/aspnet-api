namespace Demo.Application.Users.FindUser;

public sealed class FindUsersResponse
{
    public List<FindUsersItem> Users { get; init; } = [];
}

public sealed class FindUsersItem
{
    public int Id { get; set; }

    public string? Username { get; set; }

    public string? Email { get; set; }

    public string? FirstName { get; set; }

    public string? LastName { get; set; }
}
