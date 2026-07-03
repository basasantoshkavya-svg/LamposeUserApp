using LAMPOSE.ViewModels.FoodViewModels;
using LAMPOSE.ViewModels.StayInViewModels;

namespace LAMPOSE.Services.FoodServices
{
    public interface IRestaurantItemsServices
    {
        //Task<IList<RestaurantItemsViewModels>> GETLIST_RESTAURANT_MENU_ITEM(int RESTAURANT_ID, int USER_ID);
        //Task<List<RestaurantItemsViewModels>> GETLIST_RESTAURANT_MENU_ITEM( int RESTAURANT_ID,int USER_ID,string searchText="0");

        Task<List<RestaurantItemsViewModels>>
GETLIST_RESTAURANT_MENU_ITEM
(
    int RESTAURANT_ID,
    int USER_ID,
    string searchText = "0",
    int FOOD_TYPE_ID = 0
);
        Task<RestaurantItemsViewModels> GET_RESTAURANT_ITEM_BYID(int MENU_ITEM_ID);

        Task<List<RestaurantItemsViewModels>>
GET_SUGGESTION_ITEMS
(
    int RESTAURANT_ID,
    int USER_ID,
    int FOOD_TYPE_ID
);

    }
}
