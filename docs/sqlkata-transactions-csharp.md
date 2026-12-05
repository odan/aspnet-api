# Handling Database Transactions with SQLKata in C#

When an API use case makes more than one database change, those changes often represent one logical operation. If one step succeeds and a later step fails, leaving the database halfway through the operation can create inconsistent state. A database transaction gives the use case an all-or-nothing boundary.

This post walks through the transaction setup in this ASP.NET Core API project, which uses SQLKata and PostgreSQL through Npgsql.

## Decide where the transaction belongs

Use a transaction when several database operations must succeed or fail together—for example, creating an order and its lines, or changing a record and writing an audit entry. The application handler knows which repository calls make up the use case, so it defines the transaction boundary. Repositories stay responsible for building and executing their SQLKata queries.

A standalone insert or update usually does not need an explicit transaction. PostgreSQL executes each individual statement atomically. In this project, `CreateUserHandler` calls one repository insert, so it does not start an explicit transaction.

## Reuse the scoped connection

The project registers one scoped `NpgsqlConnection` and exposes that same instance as `IDbConnection` to SQLKata's scoped `QueryFactory`. `NpgsqlTransactionFactory` receives the scoped connection, opens it, and begins a transaction:

```csharp
public sealed class NpgsqlTransactionFactory(NpgsqlConnection connection)
    : ITransactionFactory
{
    public async Task<DbTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        await connection.OpenAsync(cancellationToken);
        return await connection.BeginTransactionAsync(cancellationToken);
    }
}
```

The factory hides PostgreSQL-specific setup behind `ITransactionFactory`. A handler can depend on that interface without opening connections itself. Because the transaction and `QueryFactory` use the same scoped connection, SQLKata commands can enlist in that transaction.

## Pass the transaction to every participating query

A repository method that is part of the unit of work accepts an `IDbTransaction`. Pass it, along with the cancellation token, to each SQLKata execution method:

```csharp
public Task<int> UpdateStatus(
    int id,
    string status,
    IDbTransaction transaction,
    CancellationToken cancellationToken)
{
    return db.Query("items")
        .Where("id", id)
        .UpdateAsync(
            new { status },
            transaction: transaction,
            cancellationToken: cancellationToken);
}
```

SQLKata parameterizes values such as `status`. Do not create another connection inside a repository: a command using a different connection is not part of this transaction.

## Let the handler coordinate the work

A handler starts a transaction, passes it through all participating repositories, and commits after every required step succeeds. This example shows the shape of that flow; `OrderRepository` represents repositories in an application that needs a multi-step unit of work:

```csharp
public static async Task<IResult> Handle(
    ITransactionFactory transactionFactory,
    OrderRepository repository,
    CancellationToken cancellationToken)
{
    await using var transaction =
        await transactionFactory.BeginTransactionAsync(cancellationToken);

    var orderId = await repository.InsertOrder(transaction, cancellationToken);
    await repository.InsertOrderLines(orderId, transaction, cancellationToken);

    await transaction.CommitAsync(cancellationToken);
    return Results.Ok(new { orderId });
}
```

`await using` disposes the transaction if a repository call throws before commit. Disposing an uncommitted transaction rolls it back. If the handler detects a business failure and wants to return a normal response, explicitly roll back before returning. If it catches exceptions, rollback failures should be logged separately so they do not hide the original exception. Otherwise, let the application's exception handling middleware handle the failure.

Keep the commit after all operations that must be atomic. Once committed, a later error cannot undo those changes.

## The project's rollback test

The project has an integration test that starts a transaction, inserts a user through SQLKata with the transaction parameter, simulates a failure, and rolls back. It then queries for the inserted user and verifies that the row is absent. This exercises both the enlistment of SQLKata's command and the database rollback.

## Practical checklist

- Use an explicit transaction when multiple database operations form one all-or-nothing use case.
- Begin it through `ITransactionFactory` in the handler.
- Pass the same `IDbTransaction` to every participating repository method and SQLKata call.
- Keep repositories focused on data access; do not open another connection there.
- Commit after all required operations succeed. Roll back on handled business failures, and dispose on exceptional exits.
- Skip an explicit transaction for one independent database statement.

This keeps the unit-of-work decision in the application layer while SQLKata repositories remain small and composable.
