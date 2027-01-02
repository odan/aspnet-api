namespace Demo.Application.Users.GetUser;

public static class GetUserHandler
{
    public const string RouteName = "GetUser";

    public static async Task<IResult> Handle(
        GetUserRepository repository,
        int id,
        CancellationToken cancellationToken = default)
    {
        var user = await repository.FindUserById(id, cancellationToken);

        if (user is null)
        {
            return Results.Problem(
                title: "User not found",
                statusCode: StatusCodes.Status404NotFound);
        }

        var response = new GetUserResponse
        {
            UserId = user.Id,
            UserName = user.Username,
        };

        return Results.Ok(response);
    }
}
