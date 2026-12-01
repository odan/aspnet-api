using Demo.Application.Home;
using Demo.Application.Users.CreateUser;
using Demo.Application.Users.DeleteUser;
using Demo.Application.Users.FindUser;
using Demo.Application.Users.GetUser;
using Demo.Application.Users.UpdateUser;
using Demo.Infrastructure.Persistence;
using Demo.Infrastructure.Services;

using DotNetEnv;
using DotNetEnv.Configuration;

using Microsoft.AspNetCore.Mvc;

using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Configuration
if (builder.Environment.IsDevelopment())
{
    builder.Configuration.AddDotNetEnv(".env", LoadOptions.TraversePath());
}

builder.Host.UseSerilog((context, services, loggerConfiguration) =>
{
    loggerConfiguration
        .ReadFrom.Configuration(context.Configuration)
        .Enrich.FromLogContext();

    var httpLogPath = context.Configuration["HttpLogging:FilePath"];
    if (!string.IsNullOrWhiteSpace(httpLogPath))
    {
        loggerConfiguration.WriteTo.Logger(httpLogger => httpLogger
            .Filter.ByIncludingOnly(logEvent =>
                logEvent.Properties.TryGetValue("SourceContext", out var sourceContext) &&
                sourceContext.ToString().Trim('"') ==
                    "Microsoft.AspNetCore.HttpLogging.HttpLoggingMiddleware")
            .WriteTo.File(
                httpLogPath,
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: context.HostingEnvironment.IsDevelopment() ? 30 : 14,
                shared: true));
    }
});

// Services
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<DatabaseMigrator>().Migrate();
}

// Middleware
// Apply forwarded host, scheme, and client IP before other middleware reads the request.
app.UseForwardedHeaders();
app.UseExceptionHandler();
app.UseHttpLogging();
app.UseAuthentication();
app.UseAuthorization();
app.UseRequestLocalization();

// Endpoints
app.MapOpenApi();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/openapi/v1.json", "Demo API v1");
});

app.MapGet("/", HomeHandler.Handle)
    .WithTags("Home");

var api = app.MapGroup("/api")
    .RequireAuthorization("ApiKey")
    .WithMetadata(
        new ProducesResponseTypeMetadata(StatusCodes.Status400BadRequest, typeof(HttpValidationProblemDetails), ["application/problem+json"]),
        new ProducesResponseTypeMetadata(StatusCodes.Status500InternalServerError, typeof(ProblemDetails), ["application/problem+json"]));

var users = api.MapGroup("/users")
    .WithTags("Users");

users.MapGet("/", FindUsersHandler.Handle);

users.MapGet("/{id:int}", GetUserHandler.Handle)
    .WithName(GetUserHandler.RouteName);

users.MapPost("/", CreateUserHandler.Handle)
    .Produces<CreateUserResponse>(StatusCodes.Status201Created);

users.MapPut("/{id:int}", UpdateUserHandler.Handle);

users.MapDelete("/{id:int}", DeleteUserHandler.Handle);

app.Run();

// This class is needed for the test project
public partial class Program
{
}
