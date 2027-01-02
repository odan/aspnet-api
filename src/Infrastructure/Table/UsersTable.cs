namespace Demo.Infrastructure.Table;

public sealed class UsersTable : Table
{
    public Field<int> Id { get; }

    public Field<string> Username { get; }

    public Field<string?> Email { get; }

    public Field<string?> Password { get; }

    public Field<string?> FirstName { get; }

    public Field<string?> LastName { get; }

    public Field<DateTime?> CreatedAt { get; }

    public Field<DateTime?> DateOfBirth { get; }

    public UsersTable(string? alias = null)
        : base("users", alias)
    {
        Id = new(this, "id");
        Username = new(this, "username");
        Email = new(this, "email");
        Password = new(this, "password");
        FirstName = new(this, "first_name");
        LastName = new(this, "last_name");
        CreatedAt = new(this, "created_at");
        DateOfBirth = new(this, "date_of_birth");
    }
}
