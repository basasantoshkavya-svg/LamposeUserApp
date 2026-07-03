using LAMPOSE.ViewModels.FoodViewModels;

namespace LAMPOSE.Services.FoodServices
{
    public interface IFilterServices
    {

        Task<IList<FilterMasterViewModel>> GET_FILTER_MASTER();

        Task<IList<FilterItemsViewModel>> GET_FILTER_ITEMS(int FILTER_MASTER_ID);
    }
}
