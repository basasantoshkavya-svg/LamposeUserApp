using LAMPOSE.ViewModels.CommonViewModels;

namespace LAMPOSE.Services.CommonServices
{
    public interface IShareTypeServices
    {
        Task<bool> AddUpdate_ROOM_TYPE_MASTER(ShareTypeViewModels ShareTypeVm, int USER_ID);
        Task<ShareTypeViewModels> ROOM_TYPE_MASTER_BYID(int ROOM_TYPE_ID);
        Task<IList<ShareTypeViewModels>> LIST_AD_ST_ROOM_TYPE_MASTER();
        Task<IList<ROOM_SHARING_TYPE>> GetLIST_ROOM_SHARING_TYPE(int PROPERTY_ID);
        Task<IList<ShareTypeViewModels>> ROOM_TYPE_MASTER_DD();
    }
}
