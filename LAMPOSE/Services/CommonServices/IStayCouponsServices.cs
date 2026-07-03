using LAMPOSE.ViewModels.CommonViewModels;

namespace LAMPOSE.Services.CommonServices
{
    public interface IStayCouponsServices
    {
        Task<bool> ADDUPDATE_ST_COUPONS(StayCouponsViewModels CouponsVm);
        Task<StayCouponsViewModels> ST_COUPONS_BY_ID(int COUPON_ID);
        Task<IList<StayCouponsViewModels>> ST_COUPONS_LIST();
    }
}
