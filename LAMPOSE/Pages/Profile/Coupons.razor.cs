using Blazored.LocalStorage;
using LAMPOSE.Services.CommonServices;
using LAMPOSE.Utilities;
using LAMPOSE.ViewModels.CommonViewModels;
using Microsoft.AspNetCore.Components;

namespace LAMPOSE.Pages.Profile
{
    public partial class Coupons
    {
        public List<StayCouponsViewModels> CouponsList = new List<StayCouponsViewModels>();
        [Inject] ILocalStorageService localStorage { get; set; }
        [Inject] IStayCouponsServices StayCouponsServices { get; set; }
        [Inject] public NavigationManager NavigationManager { get; set; }
        [Parameter] public string RestaurantId { get; set; }

        public int USER_ID { get; set; }
        public int COUPON_ID { get; set; }
        public int RestId { get; set; }

        protected override async Task OnInitializedAsync()
        {
            var token = await localStorage.GetItemAsync<string>("Lampose.Stay.Food.User_token");
            USER_ID = JwtHelper.GetUserId(token);

            if (!string.IsNullOrWhiteSpace(RestaurantId))
            {
                var decoded = EncodeAndDecode.DecodeFrom64(RestaurantId);
                RestId = Convert.ToInt32(decoded);
            }
            else
            {
                RestId = 0; // or handle accordingly
            }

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
        //    var CouponId = EncodeAndDecode.EncodeTo64(Convert.ToString(COUPON_ID));
        //    var RestaurantId = EncodeAndDecode.EncodeTo64(Convert.ToString(RestId));
        //    NavigationManager.NavigateTo($"/ViewCart/{RestaurantId}/{CouponId}");

        //}
    }
}
