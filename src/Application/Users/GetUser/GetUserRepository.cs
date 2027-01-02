namespace Demo.Application.Users.GetUser;

using Demo.Infrastructure.Table;

using SqlKata.Execution;

public sealed class GetUserRepository(QueryFactory db)
{
    public async Task<GetUserByIdRow?> FindUserById(int id, CancellationToken cancellationToken = default)
    {
        var users = new UsersTable();

        var user = await db.Query(users)
            .Select(
                users.Id.As("Id"),
                users.Username.As("Username"))
            .Where(users.Id, id)
            .FirstOrDefaultAsync<GetUserByIdRow>(cancellationToken: cancellationToken);

        return user;
    }
}
