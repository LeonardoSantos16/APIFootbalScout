using MongoDB.Driver;
namespace APIFootballScout.Infrastructure.Persistence.Transactions;

public sealed class MongoSessionContext(IMongoClient client) : IMongoSessionContext, IDisposable
{
    private IClientSessionHandle? _session;

    public IClientSessionHandle Session => _session ??= client.StartSession();

    public void Dispose() => _session?.Dispose();
}
