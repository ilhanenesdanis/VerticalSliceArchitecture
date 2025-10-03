using MongoDB.Driver;

namespace VerticalSliceArchitecture.API.Services;

public interface IMongoService
{
    IMongoCollection<T> GetCollection<T>();
}
