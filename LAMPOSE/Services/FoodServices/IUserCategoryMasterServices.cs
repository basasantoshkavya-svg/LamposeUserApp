using LAMPOSE.ViewModels.FoodViewModels;

namespace LAMPOSE.Services.FoodServices
{
    public interface IUserCategoryMasterServices
    {
        Task<IList<UserCategoryMasterViewModels>> GetListOf_Ad_FD_CATEGORY_MASTER();
    }
}
