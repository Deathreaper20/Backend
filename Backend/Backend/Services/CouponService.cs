using Backend.DTO.Cart_WishList;
using MongoDB.Driver;

namespace Backend.Services
{
    public class CouponService
    {
        private readonly IMongoCollection<Coupon> _coupons;

        public CouponService(MongoService mongoService)
        {
            _coupons =
            mongoService.GetCollection<Coupon>(
            "BabyStore",
            "Coupons");
        }

        public async Task<object> ValidateCoupon(
            string couponCode,
            decimal amount)
        {
            var coupon = await _coupons
                .Find(x => x.CouponCode == couponCode)
                .FirstOrDefaultAsync();

            if (coupon == null)
                return new
                {
                    Valid = false,
                    Message = "Invalid Coupon"
                };

            if (amount < coupon.MinimumOrderAmount)
                return new
                {
                    Valid = false,
                    Message = "Minimum amount not met"
                };

            decimal discount = 0;

            if (coupon.DiscountType == "Percentage")
            {
                discount =
                    amount * coupon.DiscountValue / 100;

                if (discount >
                    coupon.MaximumDiscountAmount)
                {
                    discount =
                        coupon.MaximumDiscountAmount;
                }
            }

            return new
            {
                Valid = true,
                Discount = discount,
                FinalAmount = amount - discount
            };
        }
    }

}
