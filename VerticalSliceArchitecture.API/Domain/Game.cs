
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace VerticalSliceArchitecture.API.Domain;

public sealed class Game
{
    [BsonId]
    [BsonElement(Order = 0)]
    public ObjectId Id { get; set; }
    [BsonRepresentation(BsonType.String)]
    [BsonElement(Order = 1)]
    public string Name { get; set; } = default!;
    [BsonRepresentation(BsonType.String)]
    [BsonElement(Order = 1)]
    public string Publisher { get; set; } = default!;
    [BsonRepresentation(BsonType.Int64)]
    [BsonElement(Order = 1)]
    public int ConsoleId { get; set; }
    [BsonIgnore]
    public GameConsole? Console { get; set; }
}

