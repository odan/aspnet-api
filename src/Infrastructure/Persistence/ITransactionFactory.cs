using System.Data.Common;

namespace Demo.Infrastructure.Persistence;

public interface ITransactionFactory
{
    Task<DbTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default);
}
