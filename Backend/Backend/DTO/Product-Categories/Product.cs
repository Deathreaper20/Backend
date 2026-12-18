namespace Backend.DTO.Product_Categories
{
    using MongoDB.Bson;
    using MongoDB.Bson.Serialization.Attributes;

    public class Product
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? MongoId { get; set; }

        public int Id { get; set; }
        public string Sku { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string SubCategory { get; set; } = string.Empty;
        public string Brand { get; set; } = string.Empty;

        public decimal Price { get; set; }
        public decimal DiscountPrice { get; set; }

        public int Stock { get; set; }

        public string Weight { get; set; } = string.Empty;
        public string Material { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;

        public string AgeGroup { get; set; } = string.Empty;
        public int MinAge { get; set; }
        public int MaxAge { get; set; }

        public string Gender { get; set; } = string.Empty;

        public double Rating { get; set; }
        public int ReviewCount { get; set; }

        public bool Availability { get; set; }
        public bool Featured { get; set; }
        public bool BestSeller { get; set; }
        public bool NewArrival { get; set; }
        public bool Sale { get; set; }
        public bool Offer { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool SafetyCertified { get; set; }
        public List<string> Images { get; set; }
        public List<string> Tags { get; set; }


    }
}
