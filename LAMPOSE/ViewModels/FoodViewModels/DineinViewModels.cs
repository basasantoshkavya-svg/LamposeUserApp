namespace LAMPOSE.ViewModels.FoodViewModels
{
    public class DineinViewModels
    {
        public int SLOT_ID { get; set; }
        public int RESTAURANT_ID { get; set; }
        public int SLOT_NAME { get; set; }
        public TimeSpan START_TIME { get; set; }
        public TimeSpan END_TIME { get; set; }
        public int MAX_CAPACITY { get; set; }
        public int USER_ID { get; set; }
    }



    public class DINE_SLOT_BOOKING
    {
        public int BOOKING_ID { get; set; }
        public int RESTAURANT_ID { get; set; }
        public int SLOT_ID { get; set; }
        public int USER_ID { get; set; }
        public int NO_OF_GUESTS { get; set; }
        public DateTime BOOKING_DATE { get; set; }
        public int BOOKING_STATUS { get; set; }

        public string UserName { get; set; } = "";
        public string PhoneNumber { get; set; } = "";
        public TimeSpan START_TIME { get; set; }
        public string SLOT_NAME { get; set; } = "";
        public string RESTAURANT_NAME { get; set; } = "";
    }
}
