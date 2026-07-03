namespace LAMPOSE.ViewModels.CommonViewModels
{
    public class StayCouponsViewModels
    {
        public int COUPON_ID { get; set; }
        public string COUPON_CODE { get; set; }
        public string COUPON_TITLE { get; set; }
        public string COUPON_DESCRIPTION { get; set; }
        public string DISCOUNT_TYPE { get; set; }
        public decimal DISCOUNT_VALUE { get; set; }
        public decimal MAX_DISCOUNT { get; set; }
        public decimal MIN_ORDER_VALUE { get; set; }
        public string APPLICABLE_ON { get; set; }
        public int RESTAURANT_ID { get; set; }
        public DateTime VALID_FROM { get; set; }
        public DateTime VALID_TO { get; set; }
        public int USAGE_LIMIT_PER_USER { get; set; }
        public int TOTAL_USAGE_LIMIT { get; set; }
        public int TOTAL_USED { get; set; }
    }
}
