using LAMPOSE.ViewModels.FoodViewModels;
using System.Data;

namespace LAMPOSE.Services.FoodServices
{
    public interface IRestaurantCategoryServices
    {
        Task<bool> ADDUPDATE_RESTAURANTCATEGORY(RestaurantCategoryViewModels RestaurantCategoryVm, DataTable ObjCatItems);
    }
}
