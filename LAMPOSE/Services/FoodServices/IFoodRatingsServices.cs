using LAMPOSE.ViewModels.FoodViewModels;

namespace LAMPOSE.Services.FoodServices
{
    public interface IFoodRatingsServices
    {
        Task<bool> ADDUPDATE_FD_REVIEWS(FoodRatingsViewModels FoodRatingVm);
        Task<IList<FoodRatingsViewModels>> GET_FD_REVIEWS(int RESTAURANT_ID);
        Task<FoodRatingsViewModels> GET_FD_REVIEW_BY_ID(int REVIEW_ID);
        Task<FoodRatingsViewModels> GET_REVIEW_BY_Order_ID(int ORDER_ID);
    }
}
