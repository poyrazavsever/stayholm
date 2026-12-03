using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Stayholm.Entities
{
    public class Category
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string CategoryId { get; set; }

        public string CategoryName { get; set; }

        public string CategoryDescription { get; set; }

        public string CategoryIcon { get; set; }

        public bool IsActive { get; set; }

    }
}
