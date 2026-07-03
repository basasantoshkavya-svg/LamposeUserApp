using LAMPOSE.ViewModels.FoodViewModels;

namespace LAMPOSE.Services.FoodServices
{
    public interface IRestaurantTypeMasterServices
    {
        Task<IList<RestaurantTypeMasterViewModels>> GETLIST_RESTAURANT_TYPE();
    }
}
