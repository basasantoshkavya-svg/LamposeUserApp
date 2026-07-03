using Blazored.LocalStorage;
using LAMPOSE.Pages.Bookings;
using LAMPOSE.Services.CommonServices;
using LAMPOSE.Utilities;
using LAMPOSE.ViewModels.CommonViewModels;
using Microsoft.AspNetCore.Components;

namespace LAMPOSE.Pages.Profile
{
    public partial class Voucher_Offers
    {
        public List<StayCouponsViewModels> CouponsList = new List<StayCouponsViewModels>();
        [Inject] ILocalStorageService localStorage { get; set; }
        [Inject] IStayCouponsServices StayCouponsServices { get; set; }
        [Inject] public NavigationManager NavigationManager { get; set; }
        [Parameter] public string RestaurantId { get; set; }
        [Parameter] public string Addres_Id { get; set; }
        [Parameter] public string Rtypeid { get; set; }
        [Parameter] public string CartParaId { get; set; }

        public int RestTypeId { get; set; }
        public int AddressId { get; set; }

        public int USER_ID { get; set; }
        public int COUPON_ID { get; set; }
        public int RestId { get; set; }
        public int cpid { get; set; }
        [Parameter] public string BackPara { get; set; }
        [Parameter] public string BookingId { get; set; }

        public int backPara;
        public int bookingId;


        protected override async Task OnInitializedAsync()
        {
            var token = await localStorage.GetItemAsync<string>("Lampose.Stay.Food.User_token");
            USER_ID = JwtHelper.GetUserId(token);
            RestId = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(RestaurantId));
            AddressId = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(Addres_Id));
            RestTypeId = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(Rtypeid));
            cpid = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(CartParaId));
            backPara = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(BackPara));

            bookingId = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(BookingId));



            await CouponList();
        }
        public async Task CouponList()
        {
            CouponsList = new List<StayCouponsViewModels>();

            var result = await StayCouponsServices.ST_COUPONS_LIST();

            if (result != null && result.Any())
            {
                CouponsList = result.ToList();


            }

            StateHasChanged();
        }

        //public async Task GotoViewCart(int COUPON_ID)
        //{
        //    COUPON_ID = COUPON_ID > 0 ? COUPON_ID : 0;
        //    var RestaurantId = EncodeAndDecode.EncodeTo64(Convert.ToString(RestId));
        //    var CouponId = EncodeAndDecode.EncodeTo64(Convert.ToString(COUPON_ID));
        //    var Rtypeid = EncodeAndDecode.EncodeTo64(Convert.ToString(RestTypeId));
        //    var Addres_Id = EncodeAndDecode.EncodeTo64(Convert.ToString(AddressId));
        //    var CartParaId = EncodeAndDecode.EncodeTo64(Convert.ToString(cpid));
        //    NavigationManager.NavigateTo($"/ViewCart/{RestaurantId}/{CouponId}/{Addres_Id}/{Rtypeid}/{CartParaId}");

        //}
        public void GotoViewCart(int couponId)
        {
            couponId = couponId > 0 ? couponId : 0;

            var CouponId = EncodeAndDecode.EncodeTo64(couponId.ToString());

            if (backPara == 1)
            {
                var RestaurantId = EncodeAndDecode.EncodeTo64(RestId.ToString());
                var Addres_Id = EncodeAndDecode.EncodeTo64(AddressId.ToString());
                var Rtypeid = EncodeAndDecode.EncodeTo64(RestTypeId.ToString());
                var CartParaId = EncodeAndDecode.EncodeTo64(cpid.ToString());

                NavigationManager.NavigateTo(
                    $"/ViewCart/{RestaurantId}/{CouponId}/{Addres_Id}/{Rtypeid}/{CartParaId}");
            }
            else if (backPara == 2)
            {
               
                var ParaId = EncodeAndDecode.EncodeTo64(bookingId.ToString());
                var Address_Id = EncodeAndDecode.EncodeTo64(AddressId.ToString());

                NavigationManager.NavigateTo(
                    $"/DineInPayment/{ParaId}/{CouponId}/{Address_Id}");
            }
        }

    }
       
}
