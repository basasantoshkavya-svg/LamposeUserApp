namespace LAMPOSE.ViewModels.StayInViewModels
{
    public class StayRatingsViewModels
    {
        public int REVIEW_ID { get; set; }
        public int PROPERTY_ID { get; set; }
        public int USER_ID { get; set; }
        public int BOOKING_ID { get; set; }
        public decimal RATING { get; set; }
        public string REVIEW_TEXT { get; set; }
        public DateTime REVIEW_DATE { get; set; }
        public int HELPFUL_COUNT { get; set; }
        public string PROVIDER_RESPONSE { get; set; }
        public DateTime RESPONSE_DATE { get; set; }
        public decimal OVERALL_RATING { get; set; }
        public decimal CLEANLINESS_RATING { get; set; }
        public decimal STAFF_RATING { get; set; }
        public decimal FACILITIES_RATING { get; set; }
        public decimal VALUE_RATING { get; set; }
        public string REVIEW_TITLE { get; set; }
        public int IS_VERIFIED { get; set; }
        public int IS_APPROVED { get; set; }
        public int property_type_id { get; set; }
    }
}
