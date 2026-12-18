using Backend.DTO.Users;
using MongoDB.Driver;

namespace Backend.Services
{
    public class UserService
    {
        private readonly IMongoCollection<User> _users;

        public UserService(MongoService mongoService)
        {
            _users = mongoService
            .GetCollection<User>(
            "BabyStore",
            "Users");
        }

        public async Task<User> CreateUser(User user)
        {
            await _users.InsertOneAsync(user);
            return user;
        }

        public async Task<User?> GetUser(string userId)
        {
            return await _users
              .Find(x => x.UserId == userId)
              .FirstOrDefaultAsync();
        }
        public async Task<User?> GetUser(string userId, string password)
        {
            return await _users
              .Find(x => x.Email == userId && x.Password == password)
              .FirstOrDefaultAsync();
        }
    }
}
