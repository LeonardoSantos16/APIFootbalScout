namespace APIFootballScout.Infrastructure.Persistence.Transactions;

public interface IUnitOfWork
{
    Task ExecuteInTransactionAsync(Func<Task> operation, CancellationToken cancellationToken = default);
}
