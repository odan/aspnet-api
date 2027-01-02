using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

using SqlKata.Execution;

namespace Demo.Tests;

public sealed class TestDatabase
{
    private readonly WebApplicationFactory<Program> _factory;

    public TestDatabase(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    public void ClearTables()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<QueryFactory>();

        var tableNames = db.Query("information_schema.tables")
            .Select("table_name")
            .Where("table_schema", "public")
            .Where("table_type", "BASE TABLE")
            .Where("table_name", "<>", "schemaversions")
            .Get<string>()
            .ToList();

        foreach (var tableName in tableNames)
        {
            db.Statement($"TRUNCATE TABLE {db.Compiler.Wrap(tableName)} RESTART IDENTITY CASCADE");
        }
    }

}
