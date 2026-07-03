using LAMPOSE.ViewModels.FoodViewModels;

namespace LAMPOSE.Services.FoodServices
{
    public interface IMessSubServices
    {
        Task<IList<MessSubViewModels>> Get_SubscriptionPlans(int RESTAURANT_ID);
        Task<int> UserSubscription(UserSubcriptionViewModels UserSubVm);
        Task<UserSubcriptionViewModels> UserSubscriptionById(int SUBSCRIPTION_ID);

    }
}
