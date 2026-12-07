
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace TP2_EFCore.Models;

public class Review
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    public int MovieId { get; set; }

    public double Rating { get; set; }

    public string Comment { get; set; } = string.Empty;

    public List<string> Tags { get; set; } = new();
}
