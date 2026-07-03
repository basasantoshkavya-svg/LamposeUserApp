using LAMPOSE.ViewModels.FoodViewModels;
using LAMPOSE.ViewModels.StayInViewModels;
using System.Data;

namespace LAMPOSE.Services.FoodServices
{
    public interface ICartMasterViewServices
    {
        Task<bool> AddUpdateCart(CartMasterViewModels CartVm, List<objCartItemsViewModels> objCartItemsViewModels);
        Task<IList<CartItemsViewModels>> GetCartDetails(int User_Id);
        Task<IList<CartItemsViewModels>> GetCART_ITEMSById(int User_Id);
        Task<bool> UPDATE_FD_CART_ITEMS(CartItemsViewModels CartItems);

        Task<IList<CartItemsViewModels>> GetCART_Master_ById(int User_Id);
        Task<bool> ClearCart(int CART_ID, int USER_ID);


    }
}
