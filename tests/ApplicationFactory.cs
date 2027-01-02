namespace Demo.Tests;

using System;

using DotNetEnv;
using DotNetEnv.Configuration;

using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Time.Testing;

using NLog.Config;
using NLog.Extensions.Logging;
using NLog.Targets;

using Testcontainers.PostgreSql;

// https://github.com/dotnet/AspNetCore.Docs.Samples/blob/main/test/integration-tests/8.x/IntegrationTestsSample/tests/RazorPagesProject.Tests/CustomWebApplicationFactory.cs

public class ApplicationFactory<TProgram> : WebApplicationFactory<TProgram> where TProgram : class
{
    private const string TestApiKey = "test-api-key";

    private static PostgreSqlContainer? _postgres;
    private static readonly object DatabaseLock = new();
    private TestDatabase? _database;

    public MemoryTarget Logger { get; } = new("test") { Layout = "${message:raw=true}" };

    public FakeTimeProvider Time { get; } = new();

    public TestDatabase Database
    {
        get
        {
            return _database ??= new TestDatabase((WebApplicationFactory<Program>)(object)this);
        }
    }

    public HttpClient CreateApiClient()
    {
        var client = CreateClient();
        client.DefaultRequestHeaders.Add("X-API-Key", TestApiKey);
        return client;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        DotNetEnv.Env.TraversePath().Load();

        var environmentName = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Test";

        if (environmentName == "Test" || environmentName == "CI")
        {
            // Set the environment to Test
            builder.UseEnvironment(environmentName);
            Environment.SetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", environmentName);
        }
        else
        {
            throw new Exception("Invalid Test environment");
        }

        StartDatabase();

        builder.ConfigureAppConfiguration((hostingContext, config) =>
        {
            config.Sources.Clear();
            config
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
                .AddJsonFile($"appsettings.{hostingContext.HostingEnvironment.EnvironmentName}.json", optional: true, reloadOnChange: false)
                .AddEnvironmentVariables()
                .AddDotNetEnv(".env", LoadOptions.TraversePath())
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["ConnectionStrings:Default"] = _postgres!.GetConnectionString(),
                    ["API_KEY"] = TestApiKey
                });
        });

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<TimeProvider>();
            services.AddSingleton<TimeProvider>(Time);

            services.AddSingleton<ILoggerFactory>(_ =>
            {
                var factory = new NLog.LogFactory();
                var configuration = new LoggingConfiguration(factory);
                configuration.AddRule(NLog.LogLevel.Info, NLog.LogLevel.Fatal, Logger);
                factory.Configuration = configuration;
                var provider = new NLogLoggerProvider(new NLogProviderOptions { ShutdownOnDispose = true }, factory);
                return new NLogLoggerFactory(provider);
            });
        });
    }

    private static void StartDatabase()
    {
        lock (DatabaseLock)
        {
            if (_postgres is not null)
            {
                return;
            }

            _postgres = new PostgreSqlBuilder("postgres:18-alpine")
                .WithDatabase("demo_test")
                .WithUsername("postgres")
                .WithPassword("postgres")
                .Build();

            _postgres.StartAsync().GetAwaiter().GetResult();
        }
    }

}
