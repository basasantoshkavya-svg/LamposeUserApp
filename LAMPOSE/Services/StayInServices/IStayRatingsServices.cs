using LAMPOSE.ViewModels.StayInViewModels;

namespace LAMPOSE.Services.StayInServices
{
    public interface IStayRatingsServices
    {
        Task<bool> ADDUPDATE_REVIEWS(StayRatingsViewModels StayRatingVm);
        Task<IList<StayRatingsViewModels>> GET_REVIEWS(int PROPERTY_ID);
        Task<StayRatingsViewModels> GET_REVIEWS_BY_ID(int BOOKING_ID);
    }
}
