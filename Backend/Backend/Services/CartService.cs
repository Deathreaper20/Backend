using Backend.DTO.Cart_WishList;
using MongoDB.Driver;

namespace Backend.Services
{
    public class CartService
    {
        private readonly IMongoCollection<Cart> _cart;

        public CartService(MongoService mongoService)
        {
            _cart = mongoService.GetCollection<Cart>(
            "BabyStore",
            "Carts");
        }

        public async Task AddToCart(
            string userId,
            int productId,
            int quantity,
            decimal price)
        {
            var cart = await _cart
                .Find(x => x.UserId == userId)
                .FirstOrDefaultAsync();

            if (cart == null)
            {
                cart = new Cart
                {
                    UserId = userId
                };

                cart.Items.Add(new CartItem
                {
                    ProductId = productId,
                    Quantity = quantity,
                    Price = price
                });

                await _cart.InsertOneAsync(cart);
                return;
            }

            var item = cart.Items
                .FirstOrDefault(x => x.ProductId == productId);

            if (item != null)
            {
                item.Quantity += quantity;
            }
            else
            {
                cart.Items.Add(new CartItem
                {
                    ProductId = productId,
                    Quantity = quantity,
                    Price = price
                });
            }

            await _cart.ReplaceOneAsync(
                x => x.UserId == userId,
                cart);
        }

        public async Task RemoveFromCart(
            string userId,
            int productId)
        {
            var cart = await _cart
                .Find(x => x.UserId == userId)
                .FirstOrDefaultAsync();

            if (cart == null)
                return;

            cart.Items.RemoveAll(
                x => x.ProductId == productId);

            await _cart.ReplaceOneAsync(
                x => x.UserId == userId,
                cart);
        }
        public async Task<Cart?> GetCart(string userId)
        {
            return await _cart
            .Find(x => x.UserId == userId)
            .FirstOrDefaultAsync();
        }
        public async Task UpdateQuantity(string userId,int productId,int quantity)
        {
            var cart = await GetCart(userId);

            if (cart == null)
                return;

            var item = cart.Items
            .FirstOrDefault(x => x.ProductId == productId);

            if (item != null)
            {
                item.Price = (item.Price / item.Quantity) * quantity;
                item.Quantity = quantity;
                
            }
                

            await _cart.ReplaceOneAsync(
            x => x.UserId == userId,
            cart);
        }
    }
}
