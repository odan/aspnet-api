namespace Demo.Application.Users.CreateUser;

using Demo.Application.Users.GetUser;
using Demo.Infrastructure.Security;

public static class CreateUserHandler
{
    public static async Task<IResult> Handle(
        CreateUserValidator validator,
        CreateUserRepository repository,
        PasswordHasher passwordHasher,
        ILoggerFactory loggerFactory,
        CreateUserRequest request,
        CancellationToken cancellationToken = default)
    {
        var logger = loggerFactory.CreateLogger(nameof(CreateUserHandler));
        logger.LogInformation("Create new user {request}", request);

        // Input validation
        var validationResult = await validator.ValidateRequest(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            return Results.ValidationProblem(validationResult.ToDictionary());
        }

        try
        {
            var userId = await repository.InsertUser(
                request.Username,
                request.Email,
                passwordHasher.Hash(request.Password!),
                request.FirstName,
                request.LastName,
                cancellationToken);

            // Logging
            logger.LogInformation("User created. User-ID: {userId}", userId);

            var response = new CreateUserResponse { UserId = userId };

            return Results.CreatedAtRoute(
                GetUserHandler.RouteName,
                new { id = response.UserId },
                response);
        }
        catch (Exception exception)
        {
            // Log error
            logger.LogError(exception, "Failed to create user");

            throw;
        }
    }

}
