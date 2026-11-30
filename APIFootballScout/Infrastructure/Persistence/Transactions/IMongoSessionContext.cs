using MongoDB.Driver;

namespace APIFootballScout.Infrastructure.Persistence.Transactions;

public interface IMongoSessionContext
{
    IClientSessionHandle Session { get; }
}

