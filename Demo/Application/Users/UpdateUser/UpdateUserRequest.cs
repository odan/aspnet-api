namespace Demo.Application.Users.UpdateUser;

public sealed class UpdateUserRequest
{
    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public DateTime? DateOfBirth { get; set; }
}
