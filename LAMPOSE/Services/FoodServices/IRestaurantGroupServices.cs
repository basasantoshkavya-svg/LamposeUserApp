using LAMPOSE.ViewModels.FoodViewModels;
using System.Data;

namespace LAMPOSE.Services.FoodServices
{
    public interface IRestaurantGroupServices
    {
        Task<bool> ADDUPDATEFDP_RESTAURANT(RestaurantGroupViewModels RestaurantVm, DataTable objResstaurantMasterViewModel);
        Task<RestaurantGroupViewModels> GET_RESTAURANTBYID(int USER_ID);
    }
}
