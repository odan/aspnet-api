namespace Demo.Tests;

using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

using SqlKata.Execution;

public static class TestDatabaseExtensions
{
    public static void ClearTables(this WebApplicationFactory<Program> factory)
    {
        using var scope = factory.Services.CreateScope();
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
