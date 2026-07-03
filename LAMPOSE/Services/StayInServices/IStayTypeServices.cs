using LAMPOSE.ViewModels.StayInViewModels;

namespace LAMPOSE.Services.StayInServices
{
    public interface IStayTypeServices
    {
        Task<IList<DropDownViewModels>> GetStayType_DD(int MF_ID);
    }
}
