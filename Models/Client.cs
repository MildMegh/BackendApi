using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace BackendApi.Models;

[BsonIgnoreExtraElements]
public class Client
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; }

    public bool AcceptUnsolicitedHrsaTransactions { get; set; }
    public int AccountNumberEdiDestination { get; set; }
    public int AccountNumberSource { get; set; }
}