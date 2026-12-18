using Backend.DTO.Cart_WishList;
using Backend.DTO.Product_Categories;
using Backend.DTO.Users;
using Backend.Services;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ServiceController : Controller
    {
        private readonly ProductService _service;
        private readonly UserService _userService;
        private readonly CartService _cartService;
        private readonly WishlistService _wishlistService;
        private readonly CouponService _couponService;
        private readonly AddressService _addressService;

        public ServiceController(ProductService service, UserService userService,CartService cartService,WishlistService wishlistService,CouponService couponService,AddressService addressService)
        {
            _userService = userService;
            _cartService = cartService;
            _wishlistService = wishlistService;
            _couponService = couponService;
            _addressService = addressService;
            _service = service;
        }

       

        [HttpPost("bulk-insert")]
        public async Task<IActionResult> BulkInsert([FromBody] List<Product> products)
        {
            await _service.BulkInsert(products);

            return Ok(new
            {
                Message = $"{products.Count} Products Inserted Successfully"
            });
        }
      

        [HttpGet("products")]
        public async Task<IActionResult> GetProducts([FromQuery] ProductFilterRequest request)
        {
            var data =
                await _service.GetProducts(request);

            return Ok(data);
        }


        // USER

        [HttpPost("user")]
        public async Task<IActionResult> CreateUser([FromBody] User request)
        {
            var result =
            await _userService.CreateUser(request);

            return Ok(result);
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetUser(string userId)
        {
            var result =
            await _userService.GetUser(userId);

            return Ok(result);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(Backend.DTO.Users.LoginRequest request)
        {
            var user = await _userService.GetUser(request.Email, request.Password);

            if (user == null)
                return Unauthorized("Invalid credentials");

            return Ok(new
            {
                userId = user.UserId,
                firstName = user.FirstName,
                email = user.Email
            });
        }

        // CART

        [HttpPost("cart/add")]
        public async Task<IActionResult> AddToCart([FromBody] AddToCartRequest request)
        {
            await _cartService.AddToCart(
            request.UserId,
            request.ProductId,
            request.Quantity,
            request.Price);

            return Ok("Item Added");
        }

        [HttpPut("cart/update")]
        public async Task<IActionResult> UpdateCart([FromBody] UpdateCartRequest request)
        {
            await _cartService.UpdateQuantity(
            request.UserId,
            request.ProductId,
            request.Quantity);

            return Ok("Cart Updated");
        }

        [HttpDelete("cart/remove")]
        public async Task<IActionResult> RemoveCartItem([FromBody] WishlistRequest request)
        {
            await _cartService.RemoveFromCart(
            request.UserId,
            request.ProductId);

            return Ok("Removed Successfully");
        }

        [HttpGet("cart/{userId}")]
        public async Task<IActionResult> GetCart( string userId)
        {
            return Ok(
            await _cartService.GetCart(userId));
        }
        // WISHLIST

        [HttpPost("wishlist/add")]
        public async Task<IActionResult> AddWishlist([FromBody] WishlistRequest request)
        {
            await _wishlistService.AddToWishlist(
            request.UserId,
            request.ProductId);

            return Ok("Added Successfully");
        }

        [HttpDelete("wishlist/remove")]
        public async Task<IActionResult> RemoveWishlist([FromBody] WishlistRequest request)
        {
            await _wishlistService.RemoveFromWishlist(
            request.UserId,
            request.ProductId);

            return Ok("Removed Successfully");
        }

        [HttpGet("wishlist/{userId}")]
        public async Task<IActionResult> GetWishlist(string userId)
        {
            return Ok(
            await _wishlistService.GetWishlist(userId));
        }

        // ADDRESS

        [HttpPost("address")]
        public async Task<IActionResult> AddAddress([FromBody] Address request)
        {
            await _addressService.AddAddress(request);

            return Ok("Address Added");
        }

        [HttpPut("address/{addressId}")]
        public async Task<IActionResult> UpdateAddress(string addressId,[FromBody] AddressBaseClass request)
        {
            await _addressService.UpdateAddress(
            addressId,
            request);

            return Ok("Address Updated");
        }

        [HttpDelete("address/{addressId}")]
        public async Task<IActionResult> DeleteAddress(string addressId)
        {
            await _addressService.DeleteAddress(
            addressId);

            return Ok("Address Deleted");
        }

        [HttpGet("address/{userId}")]
        public async Task<IActionResult> GetAddresses( string userId)
        {
            return Ok(
            await _addressService
            .GetAddresses(userId));
        }

        // COUPON

        [HttpPost("coupon/validate")]
        public async Task<IActionResult> ValidateCoupon( [FromBody]CouponValidationRequest request)
        {
            var result =
            await _couponService.ValidateCoupon(request.CouponCode, request.Amount);
            return Ok(result);
        }
    }
}
