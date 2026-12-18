using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Backend.DTO.Cart_WishList
{
    public class Wishlist
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string _id { get; set; }
        public string UserId { get; set; }

        public List<int> ProductIds { get; set; } = new();
    }
    public class WishlistRequest
    {
        public string UserId { get; set; } = string.Empty;

        public int ProductId { get; set; }
    }
}
