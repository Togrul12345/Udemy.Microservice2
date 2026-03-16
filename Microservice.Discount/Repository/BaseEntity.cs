using MongoDB.Bson.Serialization.Attributes;

namespace Microservice.Discount.Repository
{
    public class BaseEntity
    {
        [BsonElement("_id")]
        public Guid Id { get; set; }
    }
}
