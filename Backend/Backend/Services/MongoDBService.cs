using MongoDB.Bson;
using MongoDB.Driver;
namespace Backend.Services
{

    using MongoDB.Driver;


    public class MongoService
    {
        private readonly MongoClient _mongoClient;

        public MongoService(IConfiguration configuration)
        {
            var connectionString =
                configuration["MongoDbSettings:ConnectionString"];

            _mongoClient = new MongoClient(connectionString);
        }

        public IMongoDatabase GetDatabase(string databaseName)
        {
            return _mongoClient.GetDatabase(databaseName);
        }

        public IMongoCollection<T> GetCollection<T>(
            string databaseName,
            string collectionName)
        {
            var database = _mongoClient.GetDatabase(databaseName);

            return database.GetCollection<T>(collectionName);
        }

        public List<string> GetDatabases()
        {
            return _mongoClient
                .ListDatabaseNames()
                .ToList();
        }

        public List<string> GetCollections(string databaseName)
        {
            return _mongoClient
                .GetDatabase(databaseName)
                .ListCollectionNames()
                .ToList();
        }
    }

}
