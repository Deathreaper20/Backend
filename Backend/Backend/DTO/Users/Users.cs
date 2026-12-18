using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Backend.DTO.Users
{
    public class LoginRequest
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }
    public class User
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? _id { get; set; }
        public string UserId { get; set; } = Guid.NewGuid().ToString();

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Email { get; set; }

        public string MobileNumber { get; set; }
        public string Password { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }
    public class AddressBaseClass
    {
        public string AddressId { get; set; } = Guid.NewGuid().ToString();

        public string UserId { get; set; }

        public string ReceiverName { get; set; }

        public string ContactNumber { get; set; }

        public string? Email { get; set; }

        public string? AddressLine1 { get; set; }

        public string? AddressLine2 { get; set; }

        public string City { get; set; }

        public string State { get; set; }

        public string Country { get; set; }

        public string PostalCode { get; set; }

        public bool IsDefault { get; set; }
    }
    public class Address : AddressBaseClass
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? _id { get; set; }
       
    }
}
