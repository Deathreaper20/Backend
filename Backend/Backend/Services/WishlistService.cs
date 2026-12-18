using Backend.DTO.Cart_WishList;
using MongoDB.Driver;

namespace Backend.Services
{
    public class WishlistService
    {
        private readonly IMongoCollection<Wishlist> _wishlist;

        public WishlistService(MongoService mongoService)
        {
            _wishlist =
            mongoService.GetCollection<Wishlist>(
            "BabyStore",
            "Wishlists");
        }

        public async Task AddToWishlist(string userId,int productId)
        {
            var wl = await _wishlist
                .Find(x => x.UserId == userId)
                .FirstOrDefaultAsync();

            if (wl == null)
            {
                wl = new Wishlist
                {
                    UserId = userId,
                    ProductIds = new List<int>()
                };
            }

            if (!wl.ProductIds.Contains(productId))
                wl.ProductIds.Add(productId);

            await _wishlist.ReplaceOneAsync(
                x => x.UserId == userId,
                wl,
                new ReplaceOptions
                {
                    IsUpsert = true
                });
        }

        public async Task RemoveFromWishlist(string userId,int productId)
        {
            var wl = await _wishlist
                .Find(x => x.UserId == userId)
                .FirstOrDefaultAsync();

            if (wl == null)
                return;

            wl.ProductIds.Remove(productId);

            await _wishlist.ReplaceOneAsync(
                x => x.UserId == userId,
                wl);
        }
        public async Task<Wishlist?> GetWishlist(string userId)
        {
            return await _wishlist
                .Find(x => x.UserId == userId)
                .FirstOrDefaultAsync();
        }
    }
}
