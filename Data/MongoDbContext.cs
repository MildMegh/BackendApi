using MongoDB.Driver;
using BackendApi.Models;
using BackendApi.Settings;
using Microsoft.Extensions.Options;

namespace BackendApi.Data;

public class MongoDbContext
{
    public IMongoCollection<Client> Clients { get; }

    public MongoDbContext(IOptions<MongoDbSettings> settings)
    {
        var mongoSettings = settings.Value;

        var client = new MongoClient(mongoSettings.ConnectionString);
        var database = client.GetDatabase(mongoSettings.DatabaseName);

        Clients = database.GetCollection<Client>(mongoSettings.CollectionName);
    }
}