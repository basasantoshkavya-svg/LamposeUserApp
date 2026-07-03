using LAMPOSE.ViewModels.CommonViewModels;

namespace LAMPOSE.Services.CommonServices
{
    public interface IBannersServices
    {
        Task<bool> ADDUPDATE_AD_FD_BANNERS(BannersViewModels BannersVm);
        Task<BannersViewModels> GET_AD_FD_BANNER_BY_ID(int BANNER_ID);
        Task<IList<BannersViewModels>> GET_AD_FD_BANNERS(int MODULE_ID);
    }
}
