namespace LAMPOSE.ViewModels.FoodViewModels
{
    public class FoodRatingsViewModels
    {
        public int REVIEW_ID { get; set; }
        public int ORDER_ID { get; set; }
        public int USER_ID { get; set; }
        public int RESTAURANT_ID { get; set; }
        public decimal FOOD_RATING { get; set; }
        public decimal DELIVERY_RATING { get; set; }
        public decimal OVERALL_RATING { get; set; }
        public string REVIEW_TEXT { get; set; }
        public DateTime REVIEW_DATE { get; set; }
        public string RESTAURANT_RESPONSE { get; set; }
        public DateTime RESPONSE_DATE { get; set; }
        public int RESTAURANT_TYPE_ID { get; set; }
    }
}
