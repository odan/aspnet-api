namespace Demo.Application.Users.UpdateUser;

public static class UpdateUserHandler
{
    public static async Task<IResult> Handle(
        UpdateUserValidator validator,
        UpdateUserRepository repository,
        ILoggerFactory loggerFactory,
        int id,
        UpdateUserRequest request,
        CancellationToken cancellationToken = default)
    {
        var logger = loggerFactory.CreateLogger(nameof(UpdateUserHandler));
        logger.LogInformation("Update user {id} {request}", id, request);

        var validationResult = await validator.ValidateRequest(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            return Results.ValidationProblem(validationResult.ToDictionary());
        }

        try
        {
            await repository.UpdateUser(
                id,
                request.FirstName!,
                request.LastName!,
                request.DateOfBirth,
                cancellationToken);

            logger.LogInformation("User updated. User-ID: {userId}", id);

            return Results.NoContent();
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Failed to update user");

            throw;
        }
    }

}
