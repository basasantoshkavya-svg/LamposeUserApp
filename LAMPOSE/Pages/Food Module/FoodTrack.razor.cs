using Blazored.LocalStorage;
using LAMPOSE.Services.CommonServices;
using LAMPOSE.Services.FoodServices;
using LAMPOSE.Services.RiderServices;
using LAMPOSE.Services.StayInServices;
using LAMPOSE.Utilities;
using LAMPOSE.ViewModels.CommonViewModels;
using LAMPOSE.ViewModels.FoodViewModels;
using LAMPOSE.ViewModels.RiderViewModels;
using LAMPOSE.ViewModels.StayInViewModels;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using System.Net.Http.Json;

namespace LAMPOSE.Pages.Food_Module
{
    public partial class FoodTrack
    {
        UserMasterViewModels UserVM = new UserMasterViewModels();
        OrderMasterViewModels OrderMasterVM = new OrderMasterViewModels();
        RiderResponseViewModels RiderVm = new RiderResponseViewModels();
        RiderViewModels RiderMasterVm = new RiderViewModels();
        public List<BannersViewModels> BannerList = new List<BannersViewModels>();
        RestaurantUserViewModels RestaurantVm = new RestaurantUserViewModels();
        [Inject] IRestaurantUserServices RestaurantUserServices { get; set; }
        [Inject] IBannersServices BannersServices { get; set; }
        [Inject] ILoginServices LoginServices { get; set; }
        [Inject] IRiderResponseServices RiderResponseServices { get; set; }
        [Inject] FirebaseRealtimeService FirebaseRealtimeService { get; set; }

        [Inject] IOrderStatusServices OrderStatusServices { get; set; }
        [Inject] ILocalStorageService localStorage { get; set; }
        [Inject] public NavigationManager NavigationManager { get; set; }
        [Parameter] public string ParaId2 { get; set; }
        [Inject] IJSRuntime JS { get; set; }
        public int Orderid { get; set; }
        int MODULE_ID = 2;
        bool mapLoaded = false;
        private System.Threading.Timer? _timer;
        public double UserLatitude;

        public double UserLongitude;


        double RiderLatitude;
        double RiderLongitude;
        protected override async Task OnInitializedAsync()
        {
            Orderid = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(ParaId2));
            await OrderBy(Orderid);
            UserLatitude = await localStorage.GetItemAsync<double>("Lampose_User_Latitude");

            UserLongitude = await localStorage.GetItemAsync<double>("Lampose_User_Longitude");
            await BannersList(MODULE_ID);


            _timer = new System.Threading.Timer(async _ =>
            {
                await InvokeAsync(async () =>
                {
                    await OrderBy(Orderid);


                    if (OrderMasterVM.ORDER_STATUS >= 41 &&  RiderVm != null && RiderVm.RiderId > 0)
                    {
                        await RiderByid(
                            RiderVm.RiderId,
                            RiderVm.UserId);

                        // GET FIREBASE DATA
                        LAMPOSE.Services.CommonServices.FirebaseRiderTracking firebaseData = null;
                        try
                        {
                            firebaseData = await FirebaseRealtimeService
                                .GetRiderLocation(Orderid);
                        }
                        catch (Exception fbEx)
                        {
                            Console.WriteLine("FIREBASE FETCH ERROR : " + fbEx.Message);
                        }

                        if (firebaseData != null)
                        {
                            RiderLatitude =
                                firebaseData.Latitude;

                            RiderLongitude =
                                firebaseData.Longitude;


                            // MOVE BIKE
                            if (mapLoaded)
                            {
                                await JS.InvokeVoidAsync(
                                    "updateRiderMarker",

                                    RiderLatitude,
                                    RiderLongitude,

                                    OrderMasterVM.LATITUDE,
                                    OrderMasterVM.LONGITUDE,

                                    UserLatitude,
                                    UserLongitude
                                );
                            }
                        }
                    }

                    StateHasChanged();

                });

            }, null, 0, 5000);
        }


        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                try
                {
                    // WAIT GOOGLE MAP LOAD
                    await Task.Delay(2000);

                    // CHECK VALID DATA
                    if (
                        OrderMasterVM != null &&
                        OrderMasterVM.LATITUDE != null &&
                        OrderMasterVM.LONGITUDE != null
                    )
                    {
                        await JS.InvokeVoidAsync(
                            "initializeTrackingMap",

                            Convert.ToDouble(OrderMasterVM.LATITUDE),
                            Convert.ToDouble(OrderMasterVM.LONGITUDE),

                            Convert.ToDouble(UserLatitude),
                            Convert.ToDouble(UserLongitude)
                        );

                        // VERY IMPORTANT
                        await Task.Delay(1000);

                        mapLoaded = true;

                        Console.WriteLine("MAP LOADED SUCCESS");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(
                        "MAP LOAD ERROR : " + ex.Message
                    );
                }
            }
        }
        public async Task GetUser_ById(int USER_ID)
        {

            var result = await LoginServices.GetUser_ById(USER_ID);
            if (result != null)
            {
                UserVM = result;
            }

        }
        public async Task RiderByid(int Rider_Id = 0, int UserId = 0)
        {
            var result = await RiderResponseServices.Get_RiderMaster_ById(Rider_Id, UserId);

            if (result != null)
            {
                RiderMasterVm = result;
                await GetUser_ById(result.UserId);


            }

            StateHasChanged();
        }
        //public async Task RiderByid(int RiderId, int UserId)
        //{
        //    var result = await RiderResponseServices.Get_RiderMaster_ById(RiderId, UserId);
        //    if (result != null)
        //    {
        //        RiderMasterVm = result;
        //        await GetUser_ById(result.UserId);
        //    }

        //    StateHasChanged();
        //}
        public async Task RiderOrderById(int OrderId)
        {
            var result = await RiderResponseServices.Rider_AssignOrder_ById(OrderId);
            if (result != null)
            {
                RiderVm = result;
            }

            StateHasChanged();
        }
        public void Back()
        {
            var Address_Id = EncodeAndDecode.EncodeTo64(OrderMasterVM.ADDRESS_ID.ToString());
            NavigationManager.NavigateTo($"/FoodDashboard/{Address_Id}");
        }
        public void FoodOrderDetails()
        {
            var OrderId = EncodeAndDecode.EncodeTo64(Orderid.ToString());

            NavigationManager.NavigateTo($"/FoodOrder/{OrderId}");
        }

        public async Task BannersList(int MODULE_ID)
        {
            BannerList = new List<BannersViewModels>();

            var result = await BannersServices.GET_AD_FD_BANNERS(MODULE_ID);

            if (result != null && result.Any())
            {
                BannerList = result.ToList();


            }

            StateHasChanged();
        }
        public int card;
        public void OnClickPrev()
        {
            --card;
        }
        public void OnClickNext()
        {
            card++;
        }


        public async Task OrderBy(int ORDER_ID)
        {
            var result = await OrderStatusServices.GetOrderMaster_ById(ORDER_ID);
            if (result != null)
            {
                OrderMasterVM = result;
            }
            await Task.WhenAll(RiderOrderById(Orderid), Restaurant_ByID(OrderMasterVM.RESTAURANT_ID));
            StateHasChanged();
        }



        public async Task Restaurant_ByID(int RESTAURANT_ID)
        {

            var result = await RestaurantUserServices.Restaurant_ByID(RESTAURANT_ID);
            if (result != null)
            {
                RestaurantVm = result;
            }

            StateHasChanged();
        }
        public void Dispose()
        {
            _timer?.Dispose();
        }
        private string GetOrderStatusText(int status)
        {
            return status switch
            {
                12 => "Order Placed",
                14 => "Preparing Order",
                15 => "Assigning on Priority",
                41 => "Rider Assigned",
                44 => "Rider Reached the Restaurant",
                46 => "Rider Arrived",
                16 => "Partner is on the way",
                17 => "Delivered",
                _ => "Status Unknown"
            };
        }

        #region ridertrack

        public class FirebaseRiderTracking
        {
            public int RiderId { get; set; }

            public int OrderId { get; set; }

            public double Latitude { get; set; }

            public double Longitude { get; set; }

            public DateTime UpdatedAt { get; set; }
        }

        public async Task GetLiveRiderLocation()
        {
            try
            {
                using var http =
                    new HttpClient();

                var firebaseUrl =
                    $"https://inventory-application-36077-default-rtdb.asia-southeast1.firebasedatabase.app/RiderTracking/Order_{Orderid}.json";

                var data =
                    await http.GetFromJsonAsync<FirebaseRiderTracking>(
                        firebaseUrl);

                if (data != null)
                {
                    await JS.InvokeVoidAsync(
     "updateRiderMarker",

     // LIVE RIDER
     data.Latitude,
     data.Longitude,

     // RESTAURANT
     Convert.ToDouble(OrderMasterVM.LATITUDE),
     Convert.ToDouble(OrderMasterVM.LONGITUDE),

     // USER
     UserLatitude,
     UserLongitude);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        #endregion
    }
}
