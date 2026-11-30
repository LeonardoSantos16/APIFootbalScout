namespace APIFootballScout.Infrastructure.Persistence.Transactions;

public sealed class MongoUnitOfWork(IMongoSessionContext sessionContext) : IUnitOfWork
{
    public async Task ExecuteInTransactionAsync(Func<Task> operation, CancellationToken cancellationToken = default)
    {
        
        if (sessionContext.Session.IsInTransaction)
        {
            await operation();
            return;
        }

        await sessionContext.Session.WithTransactionAsync(
            async (_, _) =>
            {
                await operation();
                return true;
            },
            cancellationToken: cancellationToken);
    }
}
