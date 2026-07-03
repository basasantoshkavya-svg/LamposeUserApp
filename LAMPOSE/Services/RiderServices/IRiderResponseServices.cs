using LAMPOSE.ViewModels.RiderViewModels;

namespace LAMPOSE.Services.RiderServices
{
    public interface IRiderResponseServices
    {
        Task<RiderResponseViewModels> Rider_Order_Assign_ById(int RiderId);
        Task<RiderResponseViewModels> Rider_AssignOrder_ById(int OrderId);
        Task<RiderViewModels> Get_RiderMaster_ById(int Rider_Id, int UserId);

    }
}
