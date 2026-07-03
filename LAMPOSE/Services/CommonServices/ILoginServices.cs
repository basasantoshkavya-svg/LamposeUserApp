using LAMPOSE.ViewModels.CommonViewModels;
using LAMPOSE.ViewModels.StayInViewModels;

namespace LAMPOSE.Services.CommonServices
{
    public interface ILoginServices
    {
        Task<string> SendOTPAsync(string PhoneNumbe);
        //Task<string> VerifyOTPLoginAsync(string PhoneNumber, string OTP);
        Task<LoginResponseViewModel> VerifyOTPAsync(LoginViewModels model);
        //Task<bool> VerifyOTPAsync(LoginViewModels model);



        #region UserMaster

        Task<bool> AddUpdateUser_MASTER(UserMasterViewModels UserMaster);
        Task<UserMasterViewModels> GetUser_ById(int USER_ID);

        Task<IList<UserMasterViewModels>> GETUSER_TYPE_DD();
        Task<IList<UserMasterViewModels>> GetUser_List(int USER_ID);
        



        #endregion

        #region MFMaster ModuleType
        Task<IList<MFViewModels>> MF_Module_MASTERList();
        Task<IList<MFViewModels>> MessList();
        Task<IList<DropDownViewModels>> GetShortStayTypeDD();



        #endregion

        #region MFMaster UserType
        Task<IList<MFViewModels>> PartnerType_MASTERList();
        Task<IList<MFViewModels>> AdminType_MASTERList();
        Task<IList<MFViewModels>> UserType_MASTERList();


        #endregion
    }
}
