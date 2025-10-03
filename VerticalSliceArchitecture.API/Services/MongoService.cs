
using MongoDB.Driver;

namespace VerticalSliceArchitecture.API.Services;

public sealed class MongoService : IMongoService
{
    private readonly IConfiguration _configuration;
    private readonly IMongoDatabase _database;
    public MongoService(IConfiguration configuration)
    {
        _configuration = configuration;
        MongoClient client = new("mmongodb://admin:password123@mongodb:27017");
        _database = client.GetDatabase("VerticalSliceDb");
    }

    public IMongoCollection<T> GetCollection<T>()
    {
        return _database.GetCollection<T>(typeof(T).Name.ToLowerInvariant());
    }
}
