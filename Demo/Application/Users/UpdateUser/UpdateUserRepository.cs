namespace Demo.Application.Users.UpdateUser;

using Demo.Infrastructure.Table;

using SqlKata.Execution;

public sealed class UpdateUserRepository(QueryFactory db)
{
    public Task<int> UpdateUser(
        int id,
        string firstName,
        string lastName,
        DateTime? dateOfBirth,
        CancellationToken cancellationToken = default)
    {
        var users = new UsersTable();

        return db.Query(users)
            .Where(users.Id, id)
            .UpdateAsync(
                Values.Of(
                    (users.FirstName, firstName),
                    (users.LastName, lastName),
                    (users.DateOfBirth, dateOfBirth)),
                cancellationToken: cancellationToken);
    }
}
