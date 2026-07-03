
using Blazored.LocalStorage;
using LAMPOSE.Services.CommonServices;
using LAMPOSE.Services.StayInServices;
using LAMPOSE.Utilities;
using LAMPOSE.ViewModels.CommonViewModels;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Microsoft.AspNetCore.Components.Web;
namespace LAMPOSE.Pages.Profile
{
    public partial class SelectLocation
    {
        string SearchText = "";
        string Address = "";
        string Landmark = "";
        string Area = "";
        string City = "";
        string Pincode = "";

        double Latitude;
        double Longitude;

        string LocationErrorMessage = "";

        DotNetObjectReference<SelectLocation>? objRef;

        UserAddressViewModel UserAddresssVM = new UserAddressViewModel();
        UserMasterViewModels UserVM = new UserMasterViewModels();
        UserAddressViewModel EditAddressVM = new();
        [Inject] IUserAddressServices UserAddressServices { get; set; }
        [Inject] ILocalStorageService localStorage { get; set; }
        [Inject] public NavigationManager NavigationManager { get; set; }
        [Parameter] public string BparaId { get; set; }
        [Parameter] public string RestId { get; set; }
        [Parameter] public string Rtypeid { get; set; }
        [Parameter] public string CouponId { get; set; }
        [Parameter] public string CartParaId { get; set; }
        [Parameter] public string Address_Id { get; set; }
        public int RestaurentId { get; set; }
        public int RestTypeId { get; set; }
        public int COUPON_ID { get; set; }
        public int cpid { get; set; }
        public int BackPara { get; set; }
        public int USER_ID { get; set; }
        public int AddressId { get; set; }
        protected override async Task OnInitializedAsync()
        {
            var token = await localStorage.GetItemAsync<string>("Lampose.Stay.Food.User_token");
            USER_ID = JwtHelper.GetUserId(token);
            RestaurentId = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(RestId));
            RestTypeId = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(Rtypeid));
            COUPON_ID = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(CouponId));
            BackPara = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(BparaId));
            cpid = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(CartParaId));
            AddressId = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(Address_Id));

            if (AddressId > 0)
            {
                var result =
                    await UserAddressServices
                    .GETLIST_OfUSER_ADDRESS(USER_ID);

                EditAddressVM =
                    result.FirstOrDefault(x =>
                        x.ADDRESS_ID == AddressId);

                if (EditAddressVM != null)
                {
                    UserAddresssVM.ADDRESS_ID =
                        EditAddressVM.ADDRESS_ID;

                    UserAddresssVM.ADDRESS_LABLE =
                        EditAddressVM.ADDRESS_LABLE;

                    UserAddresssVM.ADDRESS_LINE1 =
                        EditAddressVM.ADDRESS_LINE1;

                    UserAddresssVM.ADDRESS_LINE2 =
                        EditAddressVM.ADDRESS_LINE2;

                    Latitude =
                        (double)EditAddressVM.LATITUDE;

                    Longitude =
                        (double)EditAddressVM.LONGITUDE;

                    Area =
                        EditAddressVM.AREA;

                    City =
                        EditAddressVM.CITY;

                    Pincode =
                        EditAddressVM.PINCODE;

                    Address =
                        EditAddressVM.ADDRESS_LINE1;

                    Landmark =
                        EditAddressVM.LANDMARK;
                }
            }

        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {


                objRef = DotNetObjectReference.Create(this);

                await JS.InvokeVoidAsync(
                    "initLocationMap",
                    objRef
                );

                await Task.Delay(500);

                // EDIT MODE
                if (AddressId > 0)
                {
                    await JS.InvokeVoidAsync(
                        "setMarker",
                        Latitude,
                        Longitude
                    );

                    await JS.InvokeVoidAsync(
                        "reverseGeocode",
                        Latitude,
                        Longitude
                    );
                }
                else
                {
                    await DetectLocation();
                }


            }
        }
        async Task DetectLocation()
        {
            LocationErrorMessage = "";

            await JS.InvokeVoidAsync(
            "getCurrentLocation"
            );
        }

        [JSInvokable]
        public void ReceiveLocation(
        double lat,
        double lng,
        string address,
        string landmark,
        string area,
        string city,
        string pincode)
        {

            Latitude = lat;
            Longitude = lng;
            Address = address;
            Landmark = landmark;
            Area = area;
            City = city;
            Pincode = pincode;
            UserAddresssVM.ADDRESS_LINE2 = area;
            StateHasChanged();

        }

        [JSInvokable]
        public void LocationError(string message)
        {

            LocationErrorMessage = message;

            StateHasChanged();
        }


        public async Task SaveAddress()
        {
            var model = new UserAddressViewModel
            {
                ADDRESS_ID = UserAddresssVM.ADDRESS_ID,
                USER_ID = USER_ID,

                ADDRESS_LINE1 = UserAddresssVM.ADDRESS_LINE1,
                ADDRESS_LINE2 = UserAddresssVM.ADDRESS_LINE2,

                LANDMARK = Landmark,
                CITY = City,
                AREA = Area,
                PINCODE = Pincode,

                LATITUDE = (decimal)Latitude,
                LONGITUDE = (decimal)Longitude,

                STATE = UserAddresssVM.STATE,
                ADDRESS_LABLE = UserAddresssVM.ADDRESS_LABLE,

                IS_DEFAULT = 1
            };

            await UserAddressServices.ADDUPDATE_UserAddress(model);
            await Back();


        }


        public async Task Back()
        {
            var BparaId = EncodeAndDecode.EncodeTo64(Convert.ToString(BackPara));
            var RestId = EncodeAndDecode.EncodeTo64(Convert.ToString(RestaurentId));
            var CouponId = EncodeAndDecode.EncodeTo64(Convert.ToString(COUPON_ID));
            var Rtypeid = EncodeAndDecode.EncodeTo64(Convert.ToString(RestTypeId));
            var CartParaId = EncodeAndDecode.EncodeTo64(Convert.ToString(cpid));
            var Address_Id = EncodeAndDecode.EncodeTo64(Convert.ToString(AddressId));
            NavigationManager.NavigateTo($"/Locations/{BparaId}/{RestId}/{CouponId}/{Rtypeid}/{CartParaId}/{Address_Id}");
        }

    
    }
}
