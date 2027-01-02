using Demo.Infrastructure.Persistence;
using Demo.Infrastructure.Table;

using Microsoft.Extensions.DependencyInjection;

using SqlKata.Execution;

namespace Demo.Tests.Infrastructure.Persistence;

public sealed class TransactionTests : IClassFixture<ApplicationFactory<Program>>
{
    private readonly ApplicationFactory<Program> _factory;

    public TransactionTests(ApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task CatchingFailureRollsBackChanges()
    {
        using var cancellationTokenSource = new CancellationTokenSource();
        var cancellationToken = cancellationTokenSource.Token;

        _factory.TruncateTables(new UsersTable());

        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<QueryFactory>();
        var transactionFactory = scope.ServiceProvider.GetRequiredService<ITransactionFactory>();

        await using var transaction = await transactionFactory.BeginTransactionAsync(cancellationToken);

        try
        {
            await db.Query("users").InsertAsync(
                new Dictionary<string, object?>
                {
                    ["username"] = "rollback-user",
                    ["email"] = "rollback@example.com"
                },
                transaction: transaction,
                cancellationToken: cancellationToken);

            throw new InvalidOperationException("Simulated failure after the database change.");
        }
        catch (InvalidOperationException)
        {
            await transaction.RollbackAsync(cancellationToken);
        }

        var userCount = await db.Query("users")
            .Where("username", "rollback-user")
            .CountAsync<int>(cancellationToken: cancellationToken);

        userCount.Should().Be(0);
    }
}
