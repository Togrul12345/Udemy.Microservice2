using MongoDB.Bson.Serialization.Attributes;

namespace Microservice.Catalog.Repository
{
    public class BaseEntity
    {
        [BsonElement("_id")]
        public Guid Id { get; set; }
    }
}
