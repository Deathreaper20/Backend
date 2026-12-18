using Backend.DTO.Users;
using MongoDB.Driver;

namespace Backend.Services
{
    public class AddressService
    {
        private readonly IMongoCollection<Address> _address;

        public AddressService(MongoService mongoService)
        {
            _address =
            mongoService.GetCollection<Address>(
            "BabyStore",
            "Addresses");
        }

        public async Task AddAddress(Address address)
        {
            await _address.InsertOneAsync(address);
        }

        public async Task<List<Address>> GetAddresses(string userId)
        {
            return await _address.Find
            (
                x => x.UserId == userId
            ).ToListAsync();
        }

        public async Task UpdateAddress(string addressId, AddressBaseClass address)
        {
            var update = Builders<Address>.Update
                .Set(x => x.UserId, address.UserId)
                .Set(x => x.ReceiverName, address.ReceiverName)
                .Set(x => x.ContactNumber, address.ContactNumber)
                .Set(x => x.Email, address.Email)
                .Set(x => x.AddressLine1, address.AddressLine1)
                .Set(x => x.AddressLine2, address.AddressLine2)
                .Set(x => x.City, address.City)
                .Set(x => x.State, address.State)
                .Set(x => x.Country, address.Country)
                .Set(x => x.PostalCode, address.PostalCode)
                .Set(x => x.IsDefault, address.IsDefault);

            await _address.UpdateOneAsync(
                x => x.AddressId == addressId,
                update
            );
        }
        public async Task DeleteAddress(string addressId)
        {
            await _address.DeleteOneAsync(
                x => x.AddressId == addressId);
        }
    }
}
