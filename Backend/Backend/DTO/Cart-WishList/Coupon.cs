namespace Backend.DTO.Cart_WishList
{
    public class Coupon
    {
        public string CouponCode { get; set; }

        public string DiscountType { get; set; }

        public decimal DiscountValue { get; set; }

        public decimal MinimumOrderAmount { get; set; }

        public decimal MaximumDiscountAmount { get; set; }

        public DateTime ValidFrom { get; set; }

        public DateTime ValidTo { get; set; }

        public bool IsActive { get; set; }
    }

    public class CouponValidationRequest
    {
        public string CouponCode { get; set; } = string.Empty;

        public decimal Amount { get; set; }
    }
}
