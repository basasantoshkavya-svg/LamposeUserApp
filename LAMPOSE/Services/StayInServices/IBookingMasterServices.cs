using LAMPOSE.ViewModels.StayInViewModels;

namespace LAMPOSE.Services.StayInServices
{
    public interface IBookingMasterServices
    {
        Task<int> AddUpdate_Booking(BookingMasterViewModels bookingVm);
        Task<BookingMasterViewModels> BOOKING_MASTER_BYID(int BOOKING_ID);
        Task<IList<BookingMasterViewModels>> GETLIST_STP_BOOKING_MASTER(int PROPERTY_ID, int USER_ID, int id, string SearchText);
        Task<IList<CancelBookingViewModel>> CancelBooking();
        Task<int> GET_BOOKING_LIST_STP_BOOKING_MASTER(int USER_ID, int BOOKING_STATUS);
    }
}
