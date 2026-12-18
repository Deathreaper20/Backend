using Backend.DTO.Product_Categories;
using MongoDB.Driver;

namespace Backend.Services
{
    public class CategoryService
    {
        private readonly IMongoCollection<Category> _categories;

        public CategoryService(
        MongoService mongoService)
        {
            _categories =
            mongoService.GetCollection<Category>(
            "BabyStore",
            "Categories");
        }

        public async Task<List<Category>> GetAll()
        {
            return await _categories
                .Find(_ => true)
                .ToListAsync();
        }

        public async Task<Category> Create(Category category)
        {
            await _categories.InsertOneAsync(category);
            return category;
        }

        public async Task Update(int categoryId, Category category)
        {
            await _categories.ReplaceOneAsync(
                x => x.CategoryId == categoryId,
                category);
        }

        public async Task Delete(int categoryId)
        {
            await _categories.DeleteOneAsync(
                x => x.CategoryId == categoryId);
        }
    }

}
