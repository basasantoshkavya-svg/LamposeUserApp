using LAMPOSE.ViewModels.FoodViewModels;

namespace LAMPOSE.Services.FoodServices
{
    public interface IDineinServices
    {
        Task<IList<DineinViewModels>> GetDineSlotsByRestaurant(int RESTAURANT_ID);




        #region  DineIn_Booking

        Task<IList<DINE_SLOT_BOOKING>> GetListDine_Bookings(int USER_ID, int RESTAURANT_ID, string BOOKING_DATE);
        Task<int> AddUpdate_DineBooking(DINE_SLOT_BOOKING DineInBookingVM);
        Task<DINE_SLOT_BOOKING> DINE_SLOT_BOOKING_BY_ID(int BOOKING_ID);


        #endregion
    }
}
