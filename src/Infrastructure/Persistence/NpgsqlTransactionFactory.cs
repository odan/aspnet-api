using System.Data.Common;

using Npgsql;

namespace Demo.Infrastructure.Persistence;

public sealed class NpgsqlTransactionFactory(NpgsqlConnection connection) : ITransactionFactory
{
    public async Task<DbTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        await connection.OpenAsync(cancellationToken);
        return await connection.BeginTransactionAsync(cancellationToken);
    }
}
