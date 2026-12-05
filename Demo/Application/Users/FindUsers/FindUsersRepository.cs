namespace Demo.Application.Users.FindUser;

using Demo.Infrastructure.Table;

using SqlKata.Execution;

public sealed class FindUsersRepository(QueryFactory db)
{
    public async Task<List<FindUsersRow>> FindUsers(
        string? username = null,
        string? email = null,
        string? firstName = null,
        string? lastName = null,
        CancellationToken cancellationToken = default)
    {
        var users = new UsersTable();

        var query = db.Query(users)
            .Select(
                users.Id.As("Id"),
                users.Username.As("Username"),
                users.Email.As("Email"),
                users.FirstName.As("FirstName"),
                users.LastName.As("LastName"))
            .OrderBy(users.Id);

        if (!string.IsNullOrWhiteSpace(username))
        {
            query.WhereLike(users.Username, $"%{username.Trim()}%");
        }

        if (!string.IsNullOrWhiteSpace(email))
        {
            query.WhereLike(users.Email, $"%{email.Trim()}%");
        }

        if (!string.IsNullOrWhiteSpace(firstName))
        {
            query.WhereLike(users.FirstName, $"%{firstName.Trim()}%");
        }

        if (!string.IsNullOrWhiteSpace(lastName))
        {
            query.WhereLike(users.LastName, $"%{lastName.Trim()}%");
        }

        var rows = await query.GetAsync<FindUsersRow>(cancellationToken: cancellationToken);

        return rows.ToList();
    }
}
