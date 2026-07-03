using Blazored.LocalStorage;
using Blazored.Toast.Services;
using LAMPOSE.Services.CommonServices;
using LAMPOSE.Utilities;
using LAMPOSE.ViewModels.CommonViewModels;
using Microsoft.AspNetCore.Components;

namespace LAMPOSE.Pages.Profile
{
    public partial class Locations
    {
        [Inject] IUserAddressServices userAddressServices { get; set; }
        public IList<UserAddressViewModel> userAddressList = new List<UserAddressViewModel>();
        [Inject] public NavigationManager NavigationManager { get; set; }

        [Inject] ILocalStorageService localStorage { get; set; }
        [Inject] IToastService ToastService { get; set; } = default!;
        [Parameter] public string BparaId { get; set; }
        [Parameter] public string RestId { get; set; }
        [Parameter] public string Rtypeid { get; set; }
        [Parameter] public string CouponId { get; set; }
        [Parameter] public string CartParaId { get; set; }
        [Parameter] public string Address_Id { get; set; }
        public int RestaurentId { get; set; }
        public int RestTypeId { get; set; }
        public int COUPON_ID { get; set; }
        bool showPopup = false; 
        int selectedAddressId;
        public int USER_ID { get; set; }
        public int cpid { get; set; }

        public bool ShowMap;
        public int BackPara { get; set; }
        protected override async Task OnInitializedAsync()
        {
            var token = await localStorage.GetItemAsync<string>("Lampose.Stay.Food.User_token");
            USER_ID = JwtHelper.GetUserId(token);

                RestaurentId = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(RestId));
                RestTypeId = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(Rtypeid));
                COUPON_ID = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(CouponId));
                BackPara = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(BparaId));
                cpid = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(CartParaId));
            selectedAddressId = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(Address_Id));

            //if (!string.IsNullOrEmpty(RestId))
            //{
            //    RestaurentId = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(RestId));
            //}
            //else
            //{
            //    BackPara = 0; // default value
            //}
            //if (!string.IsNullOrEmpty(Rtypeid))
            //{
            //    RestTypeId = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(Rtypeid));
            //}
            //else
            //{
            //    BackPara = 0; // default value
            //}
            //if (!string.IsNullOrEmpty(CouponId))
            //{
            //    COUPON_ID = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(CouponId));
            //}
            //else
            //{
            //    BackPara = 0; // default value
            //}
            //if (!string.IsNullOrEmpty(BparaId))
            //{
            //    BackPara = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(BparaId));
            // }
            //else
            //{
            //    BackPara = 0; // default value
            //}
            await LoadAddresses();
        }
        async Task LoadAddresses()
        {
            var result = await userAddressServices.GETLIST_OfUSER_ADDRESS(USER_ID);

            userAddressList = result?.ToList() ?? new List<UserAddressViewModel>();

            StateHasChanged();
        }
        public async void OnDELETEAddress(int ADDRESS_ID)
		{
            ADDRESS_ID = ADDRESS_ID;
			StateHasChanged();
		}
       
        void ShowDeletePopup(int id)
        {
            selectedAddressId = id;
            showPopup = true;
        }
        public async Task DELETEAddress(int ADDRESS_ID)
        {
            if (ADDRESS_ID == 0)
                return;

            var result = await userAddressServices.DELETE_UserAddress(ADDRESS_ID);

            if (result)
            {
                ToastService.ShowSuccess("Address deleted successfully");
                await LoadAddresses();
            }

        }

        void ClosePopup()
        {
            showPopup = false;
        }

        public async Task ConfirmDelete()
        {
            await DELETEAddress(selectedAddressId);
            showPopup = false;
        }

        //public async Task SelectAddress(UserAddressViewModel item)
        //{
        //    foreach (var addr in userAddressList)
        //    {
        //        addr.IS_DEFAULT = addr.ADDRESS_ID == item.ADDRESS_ID ? 1 : 0;
        //    }

        //    //await localStorage.SetItemAsync("SELECTED_ADDRESS", item);

        //    StateHasChanged();

        //    NavigationManager.NavigateTo("/FoodDashboard");
        //}

        public async Task SelectAddress(UserAddressViewModel item)
        {
            if (item == null || item.ADDRESS_ID == 0 || USER_ID == 0)
                return;

            var result = await userAddressServices.SET_DEFAULT_USER_ADDRESS(USER_ID, item.ADDRESS_ID);

            if (result > 0)
            {
                foreach (var addr in userAddressList)
                {
                    addr.IS_DEFAULT = addr.ADDRESS_ID == item.ADDRESS_ID ? 1 : 0;
                }

                item.IS_DEFAULT = 1;
                selectedAddressId = item.ADDRESS_ID;

                //await localStorage.SetItemAsync("SELECTED_ADDRESS", item);

                //ToastService.ShowSuccess("Address selected successfully");

                //var Addres_id = EncodeAndDecode.EncodeTo64(Convert.ToString(item.ADDRESS_ID));
                //NavigationManager.NavigateTo($"/FoodDashboard/{Addres_id}");
                await Back();
                StateHasChanged();
            }
            //else
            //{
            //    ToastService.ShowError("Unable to select address");
            //}
        }
        

        public async Task Back()
        {

            if (BackPara == 1)
            {

                var Address_Id = EncodeAndDecode.EncodeTo64(Convert.ToString(selectedAddressId));

                NavigationManager.NavigateTo($"FoodDashboard/{Address_Id}");
            }
            else if (BackPara == 2)
            {
                var Address_Id = EncodeAndDecode.EncodeTo64(Convert.ToString(selectedAddressId));
                NavigationManager.NavigateTo($"/Profile/{Address_Id}");
            }
            else if (BackPara == 3)
            {
                var Address_Id = EncodeAndDecode.EncodeTo64(Convert.ToString(selectedAddressId));
                var ParaId = EncodeAndDecode.EncodeTo64(Convert.ToString(RestaurentId));
                var CouponId = EncodeAndDecode.EncodeTo64(Convert.ToString(COUPON_ID));
                var Rtypeid = EncodeAndDecode.EncodeTo64(Convert.ToString(RestTypeId));
                var CartParaId = EncodeAndDecode.EncodeTo64(Convert.ToString(cpid));

                NavigationManager.NavigateTo($"/ViewCart/{ParaId}/{CouponId}/{Address_Id}/{Rtypeid}/{CartParaId}");
            }
        }


        public async Task GoToSelectedLocation()
        {
            var BparaId = EncodeAndDecode.EncodeTo64(Convert.ToString(BackPara));
            var RestId = EncodeAndDecode.EncodeTo64(Convert.ToString(RestaurentId));
            var CouponId = EncodeAndDecode.EncodeTo64(Convert.ToString(COUPON_ID));
            var Rtypeid = EncodeAndDecode.EncodeTo64(Convert.ToString(RestTypeId));
            var CartParaId = EncodeAndDecode.EncodeTo64(Convert.ToString(cpid));
            var Address_Id = EncodeAndDecode.EncodeTo64(Convert.ToString(selectedAddressId));
            NavigationManager.NavigateTo($"/SelectLocation/{BparaId}/{RestId}/{CouponId}/{Rtypeid}/{CartParaId}/{Address_Id}");

        }


        public async Task EditAddress(UserAddressViewModel item)
        {
            if (item == null)
                return;

            var BparaId = EncodeAndDecode.EncodeTo64(Convert.ToString(BackPara));

            var RestId = EncodeAndDecode.EncodeTo64(Convert.ToString(RestaurentId));

            var CouponId = EncodeAndDecode.EncodeTo64(Convert.ToString(COUPON_ID));

            var Rtypeid = EncodeAndDecode.EncodeTo64(Convert.ToString(RestTypeId));

            var CartParaId = EncodeAndDecode.EncodeTo64(Convert.ToString(cpid));

            var Address_Id = EncodeAndDecode.EncodeTo64(
                Convert.ToString(item.ADDRESS_ID)
            );

            NavigationManager.NavigateTo(
                $"/SelectLocation/{BparaId}/{RestId}/{CouponId}/{Rtypeid}/{CartParaId}/{Address_Id}"
            );
        }
    }
}
