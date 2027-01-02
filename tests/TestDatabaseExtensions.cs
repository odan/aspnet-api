namespace Demo.Tests;

using Demo.Infrastructure.Table;

using Microsoft.Extensions.DependencyInjection;

using SqlKata.Execution;

public static class TestDatabaseExtensions
{
    private static string[]? _tableNames;

    public static void TruncateTables(this ApplicationFactory<Program> factory)
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<QueryFactory>();

        _tableNames ??= db.Query("information_schema.tables")
            .Select("table_name")
            .Where("table_schema", "public")
            .Where("table_type", "BASE TABLE")
            .Where("table_name", "<>", "schemaversions")
            .Get<string>()
            .ToArray();

        TruncateTables(db, _tableNames);
    }

    public static void TruncateTables(this ApplicationFactory<Program> factory, params Table[] tables)
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<QueryFactory>();

        TruncateTables(db, tables.Select(table => table.TableName));
    }

    private static void TruncateTables(QueryFactory db, IEnumerable<string> tableNames)
    {
        foreach (var tableName in tableNames)
        {
            db.Statement($"TRUNCATE TABLE {db.Compiler.Wrap(tableName)} RESTART IDENTITY CASCADE");
        }
    }
}
