using LAMPOSE.ViewModels.CommonViewModels;

namespace LAMPOSE.Services.CommonServices
{
    public interface IUserAddressServices
    {
        #region User Address
        Task<bool> ADDUPDATE_UserAddress(UserAddressViewModel User);
        Task<UserAddressViewModel> GetUserAddress_ById(int ADDRESS_ID);
        Task<UserAddressViewModel> GetUserAddress_UserById(int USER_ID);
        Task<IList<UserAddressViewModel>> GETLIST_OfUSER_ADDRESS(int User_Id);
        Task<bool> DELETE_UserAddress(int ADDRESS_ID);
        Task<int> SET_DEFAULT_USER_ADDRESS(int USER_ID, int ADDRESS_ID);

        #endregion
    }
}
