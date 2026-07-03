using LAMPOSE.Pages.LoginPages;
using LAMPOSE.ViewModels.CommonViewModels;

namespace LAMPOSE.ViewModels.StayInViewModels
{
    public class PropertyMasterViewModels
    {
        public int PROPERTY_ID { get; set; }
        //public int PARTNER_USER_ID { get; set; }
        public int PROPERTY_TYPE_ID { get; set; }
        public string PROPERTY_NAME { get; set; }
        public string PROPERTY_CATEGORY { get; set; }
        public int GENDER_TYPE { get; set; }
        public string ADDRESS { get; set; }
        public string CITY { get; set; }
        public string STATE { get; set; }
        public string PINCODE { get; set; }
        public decimal LATITUDE { get; set; }
        public decimal LONGITUDE { get; set; }
        public decimal DISTANCE_FROM_CITY_CENTER { get; set; }
        public decimal MIN_PRICE_PER_DAY { get; set; }
        public decimal MIN_PRICE_PER_MONTH { get; set; }
        public decimal MIN_PRICE { get; set; }
        public decimal MAX_PRICE { get; set; }
        public decimal SECURITY_DEPOSIT { get; set; }
        public int TOTAL_ROOMS { get; set; }
        public int AVAILABLE_ROOMS { get; set; }
        public int CAPACITY { get; set; }
        public string DESCRIPTION { get; set; }
        public decimal AVERAGE_RATING { get; set; }
        public int TOTAL_REVIEWS { get; set; }
        public string AVAILABILITY_STATUS { get; set; }
        public int IS_VERIFIED { get; set; }
        public string LANDMARK { get; set; }
        public TimeSpan CHECK_IN_TIME { get; set; }
        public TimeSpan CHECK_OUT_TIME { get; set; }
        public int MIN_STAY_DAYS { get; set; }
        public string IMAGE_URL { get; set; }
        public string ADDRESS_LINE1 { get; set; }
        public string ADDRESS_LINE2 { get; set; }
        public string OWNER_NAME { get; set; }
        public string PHONE_NUMBER { get; set; }
        public string EMAIL { get; set; }
        public string PAN { get; set; }
        public string ZONE_ID { get; set; }
        public string GST_NUMBER { get; set; }
        public int GROUP_ID { get; set; }
        public int USER_ID { get; set; }
        public int is_mess { get; set; }
        public decimal mess_price { get; set; }
        public int is_fav { get; set; }
        public int favstatus { get; set; }
        public int Favourites_id { get; set; }
        public int ACTIVE { get; set; }
        public List<ImageMasterViewModels> Images { get; set; } = new List<ImageMasterViewModels>();
    }


    public class objAmenity_MappingViewModels
    {
        public int AMENITY_MAPPING_ID { get; set; }
        public int PROPERTY_ID { get; set; }
        public int AMENITY_ID { get; set; }
        public int IS_AVAILABLE { get; set; }
        public int IS_PAID { get; set; }
        public decimal AMENITY_COST { get; set; }
    }
    public class objRoomType
    {
        public int ROOM_SHARING_TYPE_ID { get; set; }
        public int PROPERTY_ID { get; set; }
        public int ROOM_TYPE_ID { get; set; }
        public decimal SHARING_COST { get; set; }
    }

    public class CancelBookingViewModel
    {
        public int CancelBookingId { get; set; }
        public string REASONS { get; set; }
    }

}

