using Blazored.LocalStorage;
using LAMPOSE.Services.CommonServices;
using LAMPOSE.Services.FoodServices;
using LAMPOSE.Services.StayInServices;
using LAMPOSE.Utilities;
using LAMPOSE.ViewModels.CommonViewModels;
using LAMPOSE.ViewModels.FoodViewModels;
using LAMPOSE.ViewModels.StayInViewModels;
using Microsoft.AspNetCore.Components;
using System.Security.Cryptography;

namespace LAMPOSE.Pages.Food_Module
{
    public partial class PaymentOptions
    {
        PaymentViewModels PayVm = new PaymentViewModels();
        OrderMasterViewModels OrderMasterVM = new OrderMasterViewModels();
        CartItemsViewModels CartVm = new CartItemsViewModels();
        UserSubcriptionViewModels SubcriptionVm = new UserSubcriptionViewModels();
        DINE_SLOT_BOOKING DineInVm = new DINE_SLOT_BOOKING();
        public List<ObjOrderItemsViewModels> OrderVm = new List<ObjOrderItemsViewModels>();

        public List<MFViewModels> MF_PayList = new List<MFViewModels>();
        [Inject] IPaymentServices PaymentServices { get; set; }
        [Inject] IDineinServices DineinServices { get; set; }
        [Inject] public NavigationManager NavigationManager { get; set; }

        [Inject] IOrderStatusServices OrderStatusServices { get; set; }
        [Inject] ICartMasterViewServices CartMasterViewServices { get; set; }
        [Inject] IMessSubServices MessSubServices { get; set; }
        [Inject] ILocalStorageService localStorage { get; set; }
        [Parameter] public string ParaId2 { get; set; }
        [Parameter] public string RefType { get; set; }

        [Parameter] public string RestaurentId { get; set; }
        [Parameter] public string CouponId { get; set; }
        [Parameter] public string RestaureTyId { get; set; }
        [Parameter] public string CartParaId { get; set; }
        [Parameter] public string Address_Id { get; set; }
        [Parameter] public string BparaId { get; set; }
        public int Orderid { get; set; }
        public string ReferanceType { get; set; }
        public int User_Id { get; set; }
        public int CART_ID { get; set; }


        public int RestId { get; set; }
        public int Coupon_Id { get; set; }
        public int RTyId { get; set; }
        public int CartPara_Id { get; set; }
        public int AddressId { get; set; }

        protected override async Task OnInitializedAsync()
        {
            var token = await localStorage.GetItemAsync<string>("Lampose.Stay.Food.User_token");
            User_Id = JwtHelper.GetUserId(token);
            Orderid = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(ParaId2));
            ReferanceType = EncodeAndDecode.DecodeFrom64(RefType);

            RestId = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(RestaurentId));
            Coupon_Id = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(CouponId));
            RTyId = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(RestaureTyId));
            CartPara_Id = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(CartParaId));
            AddressId = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(Address_Id));

            await MFPaymetList();
            if (ReferanceType == "ORDERS")
            {
                await OrderBy(Orderid);
            }
            if (ReferanceType == "SUBSCRIPTION")
            {
                await MessSubBy(Orderid);
            }
            if (ReferanceType == "DINEIN")
            {
                await DineInBy(Orderid);
            }
            var cartMaster = await CartMasterViewServices.GetCART_Master_ById(User_Id);

            if (cartMaster != null && cartMaster.Any())
            {
                CART_ID = cartMaster.First().CART_ID;
            }

        }

      
        public async Task MFPaymetList()
        {
            MF_PayList = new List<MFViewModels>();
            var result = await PaymentServices.MF_PAYMENT_LIST();
            if (result != null)
            {
                foreach (var item in result)
                {

                    MF_PayList.Add(new MFViewModels()
                    {
                        MfId = item.MfId,
                        ParameterName = item.ParameterName,
                        ParameterValue1 = item.ParameterValue1,


                    });
                }


            }
            StateHasChanged();
        }

        //async Task PlaceOrderFinal()
        //{
        //    try
        //    {
        //        await OrderStatusServices.UpdateOrderStatus(OrderCode, 12, User_Id);

        //        // Optional: navigate to success page
        //        NavigationManager.NavigateTo("/OrderSuccess");
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine(ex.Message);
        //    }
        //}
        int selectedPaymentId = 0;


        public async Task OrderBy(int ORDER_ID)
        {
            var result = await OrderStatusServices.GetOrderMaster_ById(ORDER_ID);
            if (result != null)
            {
                OrderMasterVM = result;
            }

            StateHasChanged();
        }
        public async Task MessSubBy(int SUBSCRIPTION_ID)
        {
            var result = await MessSubServices.UserSubscriptionById(SUBSCRIPTION_ID);
            if (result != null)
            {
                SubcriptionVm = result;
            }

            StateHasChanged();
        }
        public async Task DineInBy(int BOOKING_ID)
        {
            var result = await DineinServices.DINE_SLOT_BOOKING_BY_ID(BOOKING_ID);
            if (result != null)
            {
                DineInVm = result;
            }

            StateHasChanged();
        }

        public async Task HandleSumbit()
        {
            if (ReferanceType == "ORDERS")
            {
                OrderMasterViewModels tmpOrderMasterVM = new OrderMasterViewModels();

                tmpOrderMasterVM.ORDER_CODE = OrderMasterVM.ORDER_CODE;
                tmpOrderMasterVM.USER_ID = User_Id;
                tmpOrderMasterVM.ORDER_STATUS = 12;
                tmpOrderMasterVM.PAYMENT_TYPE = selectedPaymentId;
                await OrderStatusServices.UpdateOrderStatus(tmpOrderMasterVM);

                PayVm.ReferenceId = Orderid;
                PayVm.UserId = User_Id;
                PayVm.PaymentMethod = selectedPaymentId;
                PayVm.Amount = OrderMasterVM.TOTAL_AMOUNT;
                PayVm.ReferenceType = ReferanceType;

                var result = await PaymentServices.Payments_Add(PayVm);
                var result1 = await CartMasterViewServices.ClearCart(CART_ID, User_Id);
                await OrderBy(Orderid);
                if (OrderMasterVM != null && OrderMasterVM.ORDER_STATUS == 12)
                {
                    var OrderId = EncodeAndDecode.EncodeTo64(Orderid.ToString());
                    NavigationManager.NavigateTo($"/Confirmed/{OrderId}");
                }

                //ReferenceId= OrderMasterVM.Orderid,


            }

            if (ReferanceType == "SUBSCRIPTION")
            {
                PayVm.ReferenceId = Orderid;
                PayVm.UserId = User_Id;
                PayVm.PaymentMethod = selectedPaymentId;
                PayVm.Amount = SubcriptionVm.PLAN_AMOUNT;
                PayVm.ReferenceType = ReferanceType;

                var result = await PaymentServices.Payments_Add(PayVm);
                var OrderId = EncodeAndDecode.EncodeTo64(Orderid.ToString());
                NavigationManager.NavigateTo($"/SubscriptionConfrimed/{OrderId}");
            }

            if (ReferanceType == "DINEIN")
            {
                PayVm.ReferenceId = Orderid;
                PayVm.UserId = User_Id;
                PayVm.PaymentMethod = selectedPaymentId;
                PayVm.Amount = SubcriptionVm.PLAN_AMOUNT;
                var OrderId = EncodeAndDecode.EncodeTo64(Orderid.ToString());
                NavigationManager.NavigateTo($"/FoodDashboard/{OrderId}");
            }

        }






        //public async Task SavePayment()
        //{

        //    var Paymentform = new PaymentViewModels
        //    {
        //        PaymentId = PayVm.PaymentId,
        //        OrderId = PayVm.OrderId,
        //        UserId = PayVm.UserId,
        //        PaymentMethod = selectedPaymentId,
        //        PaymentGateway = PayVm.PaymentGateway,
        //        GatewayTransactionId = PayVm.GatewayTransactionId,
        //        GatewayOrderId = PayVm.GatewayOrderId,
        //        Amount = PayVm.Amount,
        //        Currency = PayVm.Currency,
        //        PaymentStatus = PayVm.PaymentStatus,
        //        FailureReason = PayVm.FailureReason,
        //        PaidAt = PayVm.PaidAt
        //    };
        //    var result = await PaymentServices.Payments_Add(Paymentform);

        //    StateHasChanged();
        //}

        void SelectPayment(int mfId)
        {
            if (selectedPaymentId == mfId)
            {
                // 🔁 Unselect if clicked again
                selectedPaymentId = 0;
            }
            else
            {
                selectedPaymentId = mfId;
            }
        }

        public async Task Back()
        {
            var OrderId = EncodeAndDecode.EncodeTo64(Orderid.ToString());
            var ParaId = EncodeAndDecode.EncodeTo64(Convert.ToString(RestId));
            var CouponId = EncodeAndDecode.EncodeTo64(Convert.ToString(Coupon_Id));
            var Addres_Id = EncodeAndDecode.EncodeTo64(Convert.ToString(AddressId));
            var Rtypeid = EncodeAndDecode.EncodeTo64(Convert.ToString(RTyId));
            var CartParaId = EncodeAndDecode.EncodeTo64(Convert.ToString(CartPara_Id));
            var BparaId = EncodeAndDecode.EncodeTo64(Convert.ToString(2));

            if (ReferanceType == "ORDERS")
            {
                NavigationManager.NavigateTo($"/ViewCart/{ParaId}/{CouponId}/{Addres_Id}/{Rtypeid}/{CartParaId}");
            }

            if (ReferanceType == "SUBSCRIPTION")
            {
                NavigationManager.NavigateTo($"/ChoosePlan/{ParaId}/{Rtypeid}/{Addres_Id}");
            }

            if (ReferanceType == "DINEIN")
            {
                NavigationManager.NavigateTo($"/DineInPayment/{OrderId}/{BparaId}/{Addres_Id}");
            }

        }

    }
}



