using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

using RealEstateMillion.Domain.Common;
public class Property : IEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.String)]
    public Guid Id { get; set; }

    [BsonElement("idOwner")]
    [BsonRepresentation(BsonType.String)]
    public Guid IdOwner { get; set; }

    [BsonElement("name")]
    public string Name { get; set; } = string.Empty;

    [BsonElement("address")]
    public string Address { get; set; } = string.Empty;

    [BsonElement("price")]
    public decimal Price { get; set; }

    [BsonElement("codeInternal")]
    public string CodeInternal { get; set; } = string.Empty;

    [BsonElement("year")]
    public int Year { get; set; }

    [BsonElement("images")]
    public List<PropertyImage> Images { get; set; } = new();
}
