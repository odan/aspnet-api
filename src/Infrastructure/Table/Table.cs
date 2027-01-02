namespace Demo.Infrastructure.Table;

public abstract class Table
{
    protected Table(string tableName, string? alias = null)
    {
        TableName = tableName;
        Alias = alias;
    }

    public string TableName { get; }

    public string? Alias { get; }

    public override string ToString()
    {
        return Alias == null
            ? TableName
            : $"{TableName} AS {Alias}";
    }

    public static implicit operator string(Table table)
        => table.ToString();
}
