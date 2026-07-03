using LAMPOSE.ViewModels.FoodViewModels;
using LAMPOSE.ViewModels.StayInViewModels;
using System.Data;

namespace LAMPOSE.Services.StayInServices
{
    public interface IOrderStatusServices
    {
        Task<int> PlaceOrder(OrderMasterViewModels Order, List<ObjOrderItemsViewModels> ObjOrderItemsViewModels);

        Task<bool> UpdateOrderStatus(OrderMasterViewModels Order);
        Task<IList<OrderMasterViewModels>> GetListOfOrderMaster(int USER_ID);
        Task<OrderMasterViewModels> GetOrderMaster_ById(int ORDER_ID);
        Task<IList<OrderItemsViewModels>> GETLIST_ORDER_ITEMS(int ORDER_ID);

    }
}
