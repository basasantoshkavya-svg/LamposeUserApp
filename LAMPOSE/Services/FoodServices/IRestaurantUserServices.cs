using LAMPOSE.ViewModels.FoodViewModels;

namespace LAMPOSE.Services.FoodServices
{
    public interface IRestaurantUserServices
    {
        //Task<bool> ADDUPDATE_FDP_RESTAURANT_MASTER(RestaurantUserViewModels RestaurantVm);
        //// Task<int> ADDUPDATE_FDP_RESTAURANT_MASTER(RestaurantUserViewModels RestaurantVm);
        Task<IList<RestaurantUserViewModels>> GETLIST_RESTAURANTMaster(int USER_ID);
        Task<IList<RestaurantUserViewModels>> GetListBy_TypeId_Restaurentmaster(int RESTAURANT_TYPE_ID, string SearchText);
        //Task<RestaurantUserViewModels> GET_RESTAURANT_Master_BYID(int USER_ID, int RESTAURANT_TYPE_ID);

        Task<IList<RestaurantUserViewModels>> GET_RESTAURANT_Master_BYID(int USER_ID, int RESTAURANT_TYPE_ID);


        Task<RestaurantUserViewModels> Restaurant_ByID(int RESTAURANT_ID);


        Task<IList<RestaurantUserViewModels>> Get_FILTER_LIST_Restaurentmaster(
int RESTAURANT_TYPE_ID,
string SearchText,
int CATEGORY_ID,
string FILTER_VALUE,
decimal LATITUDE,
decimal LONGITUDE,
int PAGE_NUMBER,
int PAGE_SIZE
);

    }
}
