using LAMPOSE.ViewModels.CommonViewModels;
using LAMPOSE.ViewModels.FoodViewModels;

namespace LAMPOSE.Services.FoodServices
{
    public interface IPaymentServices
    {
        Task<bool> Payments_Add(PaymentViewModels PaymentVm);
        Task<IList<PaymentViewModels>> Payments_List(int OrderId);
        Task<IList<PaymentViewModels>> Payments_ById(int PaymentId);
        Task<IList<MFViewModels>> MF_PAYMENT_LIST();

    }
}
