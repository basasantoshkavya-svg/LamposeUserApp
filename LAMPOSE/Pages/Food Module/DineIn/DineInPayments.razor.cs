using Blazored.LocalStorage;
using LAMPOSE.Pages.Profile;
using LAMPOSE.Services.CommonServices;
using LAMPOSE.Services.FoodServices;
using LAMPOSE.Services.StayInServices;
using LAMPOSE.Utilities;
using LAMPOSE.ViewModels.CommonViewModels;
using LAMPOSE.ViewModels.FoodViewModels;
using LAMPOSE.ViewModels.StayInViewModels;
using Microsoft.AspNetCore.Components;

namespace LAMPOSE.Pages.Food_Module.DineIn
{
    public partial class DineInPayments
    {
        DINE_SLOT_BOOKING DineInVm = new DINE_SLOT_BOOKING();
        [Inject] IDineinServices DineinServices { get; set; }
        [Inject] ILocalStorageService localStorage { get; set; }
        [Inject] public NavigationManager NavigationManager { get; set; }
        [Inject] IStayCouponsServices StayCouponsServices { get; set; }

        [Parameter] public string CouponId { get; set; }
        [Parameter] public string BackPara { get; set; }
        [Parameter] public string BookingId { get; set; }

        public int backPara;
        public int Booking_Id;

        public int COUPON_ID { get; set; }
        public StayCouponsViewModels AppliedCoupon { get; set; }
        [Inject] public DineInPaymentState PaymentState { get; set; }
        //public decimal DiscountAmount { get; set; } = 0;
        public decimal PayableAmount => Math.Max(0, BillAmount - DiscountAmount + 0); //0=GST

        [Parameter] public string ParaId { get; set; }
        [Parameter] public string BparaId { get; set; }
        [Parameter] public string Address_Id { get; set; }

        public int DineinId { get; set; }
        public int AddressId { get; set; }
        public int User_Id { get; set; }
        public string ReferenceType = "DINEIN";
        public decimal DiscountAmount { get; set; } = 0;
        decimal BillAmount = 0;
        protected override async Task OnInitializedAsync()
        {
            var token = await localStorage.GetItemAsync<string>("Lampose.Stay.Food.User_token");
            User_Id = JwtHelper.GetUserId(token);
            DineinId = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(ParaId));
            AddressId = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(Address_Id));

            // Restore saved state FIRST

            BillAmount = PaymentState.BillAmount;

            COUPON_ID = 0;
            DiscountAmount = 0;
            AppliedCoupon = null;

            if (!string.IsNullOrWhiteSpace(CouponId))
            {
                COUPON_ID = Convert.ToInt32(
                    EncodeAndDecode.DecodeFrom64(CouponId));
                Console.WriteLine($"Route Coupon : {COUPON_ID}");

                if (COUPON_ID > 0)
                {
                    PaymentState.CouponId = COUPON_ID;

                    await ApplyCoupon(COUPON_ID);

                }
            }
            backPara = string.IsNullOrEmpty(BackPara) ? 0: Convert.ToInt32(EncodeAndDecode.DecodeFrom64(BackPara));

                if (!string.IsNullOrEmpty(BookingId))
                {
                    Booking_Id = Convert.ToInt32(
                        EncodeAndDecode.DecodeFrom64(BookingId));
                }
              

            
            await DineinBookingById(DineinId);


        }
        public async Task DineinBookingById(int BOOKING_ID)
        {
            var result = await DineinServices.DINE_SLOT_BOOKING_BY_ID(BOOKING_ID);
            if (result != null)
            {
                DineInVm = result;
            }

            StateHasChanged();
        }
        public void Payment()
        {

            var ParaId2 = EncodeAndDecode.EncodeTo64(Convert.ToString(DineinId));
            var RefType = EncodeAndDecode.EncodeTo64(ReferenceType);
            var RestaurentId = EncodeAndDecode.EncodeTo64(Convert.ToString(0));//id = restaurent id
            var CouponId = EncodeAndDecode.EncodeTo64(Convert.ToString(COUPON_ID));
            var RestaureTyId = EncodeAndDecode.EncodeTo64(Convert.ToString(0));
            var CartParaId = EncodeAndDecode.EncodeTo64(Convert.ToString(0));
            var Address_Id = EncodeAndDecode.EncodeTo64(Convert.ToString(0));
            var BparaId = EncodeAndDecode.EncodeTo64(Convert.ToString(2));
            PaymentState.Clear();
            //NavigationManager.NavigateTo($"/PaymentOptions/{ParaId2}/{RefType}");

            NavigationManager.NavigateTo($"/PaymentOptions/{ParaId2}/{RefType}/{RestaurentId}/{CouponId}/{RestaureTyId}/{CartParaId}/{Address_Id}/{BparaId}");

        }

        public void Back()
        {
            var BparaId = EncodeAndDecode.EncodeTo64(Convert.ToString(2));
            var Address_Id = EncodeAndDecode.EncodeTo64(Convert.ToString(AddressId));
            NavigationManager.NavigateTo($"/FoodBookings/{BparaId}/{Address_Id}");



        }

        public async Task ApplyCoupon(int couponId)
        {
            var coupon = await StayCouponsServices.ST_COUPONS_BY_ID(couponId);

            if (coupon == null)
                return;

            AppliedCoupon = coupon;

            if (coupon.DISCOUNT_TYPE == "PERCENT")
            {
                DiscountAmount = BillAmount * coupon.DISCOUNT_VALUE / 100;
            }
            else
            {
                DiscountAmount = coupon.DISCOUNT_VALUE;
            }

            DiscountAmount = Math.Min(DiscountAmount, BillAmount);
            Console.WriteLine($"ApplyCoupon called : {couponId}");

            StateHasChanged();
        }
        
        public void GotoVouchers()
        {
           
            var RestaurantId = EncodeAndDecode.EncodeTo64(Convert.ToString(DineInVm.RESTAURANT_ID));

            var Addres_Id = EncodeAndDecode.EncodeTo64(Convert.ToString(AddressId));

            var Rtypeid = EncodeAndDecode.EncodeTo64("0");

            var CartParaId = EncodeAndDecode.EncodeTo64("0");
            var BackPara = EncodeAndDecode.EncodeTo64("2");
            var BookingId = EncodeAndDecode.EncodeTo64(DineinId.ToString());
            PaymentState.BillAmount = BillAmount;
            PaymentState.CouponId = COUPON_ID;
            PaymentState.BookingId = DineinId;

            NavigationManager.NavigateTo($"/Voucher_Offers/{RestaurantId}/{Addres_Id}/{Rtypeid}/{CartParaId}/{BackPara}/{BookingId}");
        }
        public void RemoveCoupon()
        {
            COUPON_ID = 0;
            DiscountAmount = 0;
            AppliedCoupon = null;

            PaymentState.CouponId = 0;

            StateHasChanged();
        }

    }
}
