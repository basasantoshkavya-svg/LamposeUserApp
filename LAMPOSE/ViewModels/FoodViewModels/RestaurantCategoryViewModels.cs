namespace LAMPOSE.ViewModels.FoodViewModels
{
    public class RestaurantCategoryViewModels
    {

        public int UNIT_ID { get; set; }
        public int USER_ID { get; set; }
        public int RESTAURANT_CATEGORY_ID{ get; set; }
        public int RESTAURANT_ID { get; set; }
        public string GROUP_NAME { get; set; }
        public string GROUP_DESCRIPTION { get; set; }
        public int CATEGORY_ID { get; set; }
        public string GROUP_TYPE { get; set; }
        public int DISPLAY_ORDER { get; set; }
        public int ACTIVE { get; set; }
        public int STATUS { get; set; }
        public DateTime CREATED_DATE { get; set; }
        public DateTime UPDATED_DATE { get; set; }
        public int CREATED_BY { get; set; }
        public int UPDATED_BY { get; set; }


    }
    public class ObjCatItems
    {
        public int UNIT_ID { get; set; }
        public int MENU_ITEM_ID { get; set; }
        public int RESTAURANT_ID { get; set; }
        public int RESTAURANT_CATEGORY_ID{ get; set; }
        public string ITEM_TYPE { get; set; }
        public string ITEM_CODE { get; set; }
        public string ITEM_NAME { get; set; }
        public string ITEM_DESCRIPTION { get; set; }
        public int CATEGORY_ID { get; set; }
        public int FOOD_TYPE_ID { get; set; }
        public decimal BASE_PRICE { get; set; }
        public decimal DISCOUNT_PRICE { get; set; }
        public decimal DISCOUNT_PERCENT { get; set; }
        public string SERVING_SIZE { get; set; }
        public int PREP_TIME_MINUTES { get; set; }
        public int IS_AVAILABLE { get; set; }
        public int IS_BESTSELLER { get; set; }
        public int IS_RECOMMENDED { get; set; }
        public int IS_SPICY { get; set; }
        public int IS_NEW { get; set; }
        public string ADDON_APPLICABLE_TO { get; set; }
        public int IS_ADDON_REQUIRED { get; set; }
        public int IS_COMBO { get; set; }
        public string COMBO_DESCRIPTION { get; set; }
        public string ITEM_IMAGE { get; set; }
        public int DISPLAY_ORDER { get; set; }
        public decimal AVERAGE_RATING { get; set; }
        public decimal TOTAL_REVIEWS { get; set; }


    }
}
    