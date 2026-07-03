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
using Microsoft.JSInterop;
using System;
using System.Reflection;
using System.Text.Json;

namespace LAMPOSE.Pages.Food_Module
{
    public partial class FoodDashboard
    {
        public UserAddressViewModel SelectedAddress = new();
        RestaurantUserViewModels RestaurantVm = new RestaurantUserViewModels();
        UserAddressViewModel AddressVm = new UserAddressViewModel();

        //public List<CommonProcsViewModels> GridData = new List<CommonProcsViewModels>();
        public List<RestaurantItemsViewModels> RestImgList = new List<RestaurantItemsViewModels>();
        CartItemsViewModels CartVm = new CartItemsViewModels();
        [Inject] ICartMasterViewServices CartMasterViewServices { get; set; }
        [Inject] IOrderStatusServices OrderStatusServices { get; set; }

        public List<RestaurantUserViewModels> GridData = new List<RestaurantUserViewModels>();
        public List<BannersViewModels> BannerList = new List<BannersViewModels>();
        public List<RestaurantTypeMasterViewModels> TypeListData = new List<RestaurantTypeMasterViewModels>();
        public List<UserCategoryMasterViewModels> CatListData = new List<UserCategoryMasterViewModels>();
        public Dictionary<int, List<string>> RestaurantImages = new();
        UserAddressViewModel UserAddresssVM = new UserAddressViewModel();
        public List<CartItemsViewModels> GridDataCart = new List<CartItemsViewModels>();

        public List<FilterMasterViewModel> FilterMasterList = new();

        public Dictionary<int, List<FilterItemsViewModel>> FilterItemsDictionary = new();

        [Inject] IRestaurantUserServices RestaurantUserServices { get; set; }
        [Inject] IRestaurantItemsServices RestaurantItemsServices { get; set; }

        [Inject] IBannersServices BannersServices { get; set; }
        [Inject] IRestaurantTypeMasterServices RestaurantTypeMasterServices { get; set; }
        [Inject] IUserCategoryMasterServices UserCategoryMasterServices { get; set; }
        [Inject] IUserAddressServices UserAddressServices { get; set; }
        [Inject] ILocalStorageService localStorage { get; set; }
        [Inject] public NavigationManager NavigationManager { get; set; }
        [Parameter] public string ParaLocation { get; set; }
        [Inject] public IJSRuntime JS { get; set; }
        [Inject]
        IFilterServices FilterServices { get; set; }
        public int USER_ID { get; set; }
        int MODULE_ID = 2;  //Food Module_id

        int FLBack = 1;
        int GotoViewCart = 1;
        [Parameter] public string Address_Id { get; set; }

        public int AddressId;
        public int CART_ID { get; set; }
        public bool Cartpopupdilog { get; set; }
        public bool clearcarpopupdiloag { get; set; }
        public bool ShowOrderPopup { get; set; }

        public int ORDER_ID { get; set; }

        public int ORDER_STATUS { get; set; }
        private System.Threading.Timer? _timer;

        public double UseLatitude;

        public double UseLongitude;
        protected override async Task OnInitializedAsync()
        {
            var token = await localStorage.GetItemAsync<string>("Lampose.Stay.Food.User_token");
            USER_ID = JwtHelper.GetUserId(token);

            AddressId =
  Convert.ToInt32(
      EncodeAndDecode.DecodeFrom64(Address_Id)
  );

            if (AddressId > 0)
            {
                SelectedAddress =
                await UserAddressServices
                .GetUserAddress_ById(AddressId);
            }
            //  SelectedAddress =
            //await localStorage.GetItemAsync<UserAddressViewModel>
            //(
            //    "SELECTED_ADDRESS"
            //);

            if (SelectedAddress != null)
            {
                UserLatitude =
                Convert.ToDecimal(SelectedAddress.LATITUDE);

                UserLongitude =
                Convert.ToDecimal(SelectedAddress.LONGITUDE);
            }

            _ = LoadAllData();
            await LoadOrderStatus();

            _timer = new System.Threading.Timer(async _ =>
            {
                await InvokeAsync(async () =>
                {
                    await LoadOrderStatus();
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
                    // CALL JS
                    await JS.InvokeVoidAsync(
                        "getAndStoreCurrentLocation"
                    );

                    // READ FROM BROWSER STORAGE
                    var lat =
                        await JS.InvokeAsync<string>(
                            "localStorage.getItem",
                            "Lampose_User_Latitude"
                        );

                    var lng =
                        await JS.InvokeAsync<string>(
                            "localStorage.getItem",
                            "Lampose_User_Longitude"
                        );

                    if (!string.IsNullOrWhiteSpace(lat) &&
                        !string.IsNullOrWhiteSpace(lng))
                    {
                        UseLatitude =
                            Convert.ToDouble(lat);

                        UseLongitude =
                            Convert.ToDouble(lng);

                        UserLatitude =
                            Convert.ToDecimal(lat);

                        UserLongitude =
                            Convert.ToDecimal(lng);

                        // SAVE TO SELECTED ADDRESS
                        if (AddressId == 0)
                        {
                            using var http =
                                new HttpClient();

                            http.DefaultRequestHeaders.Add(
                                "User-Agent",
                                "LAMPOSE"
                            );

                            var url =
                            $"https://nominatim.openstreetmap.org/reverse?format=json&lat={UseLatitude}&lon={UseLongitude}&addressdetails=1";

                            var response =
                                await http.GetStringAsync(url);

                            using JsonDocument doc =
                                JsonDocument.Parse(response);

                            var root =
                                doc.RootElement;

                            if (
                                root.TryGetProperty(
                                    "address",
                                    out JsonElement address
                                )
                            )
                            {
                                string area =
                                    address.TryGetProperty(
                                        "suburb",
                                        out JsonElement suburb
                                    )
                                    ? suburb.GetString()
                                    : "";

                                string city =
                                    address.TryGetProperty(
                                        "city",
                                        out JsonElement cityValue
                                    )
                                    ? cityValue.GetString()
                                    : "Unknown";

                                SelectedAddress =
                                    new UserAddressViewModel
                                    {
                                        ADDRESS_LABLE =
                                            "Current Location",

                                        AREA = area,

                                        CITY = city,

                                        LATITUDE =
                                            Convert.ToDecimal(UseLatitude),

                                        LONGITUDE =
                                            Convert.ToDecimal(UseLongitude)
                                    };

                                await RestaurantList(
                                    SelectedRestaurantTypeId
                                );

                                StateHasChanged();
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }
        private async Task LoadOrderStatus()
        {
            var result = await OrderStatusServices.GetOrderMaster_ById(ORDER_ID);

            if (result != null)
            {
                ORDER_STATUS = result.ORDER_STATUS;
            }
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
                41 => "Rider is Assigned",
                44 => "Rider Reached the Restaurant",
                46 => "Rider Arrived",
                16 => "Partner is on the way",
                17 => "Delivered",
                _ => "Status Unknown"
            };
        }

        public async Task ClearCart()
        {
            if (CART_ID > 0)
            {
                await CartMasterViewServices.ClearCart(CART_ID, USER_ID);
                clearcarpopupdiloag = false;
                Cartpopupdilog = false;
                StateHasChanged();
            }
        }
        public async Task GetUserAddress_ById(int ADDRESS_ID)
        {
            var result = await UserAddressServices.GetUserAddress_ById(ADDRESS_ID);
            if (result != null)
            {
                AddressVm = result;
            }

            StateHasChanged();
        }
        // CLASS LEVEL VARIABLE
        private int SelectedRestaurantTypeId;
        private async Task LoadAllData()
        {
            await Task.WhenAll( RestaurantList(1),
            UserCategoryList(),
                RestaurantTypeList(),
                BannersList(MODULE_ID), CartList(USER_ID), LoadFilters()
            );
            
            CartCount = GridDataCart.Count(x => x.QUANTITY > 0);
            if (CartCount > 0)
            {
                Cartpopupdilog = true;
            }
            var defaultType = TypeListData.FirstOrDefault(x => x.RESTAURANT_TYPE_ID == 1);
            if (defaultType != null)
            {
                SelectedRestaurantTypeId =
                defaultType.RESTAURANT_TYPE_ID;
            }
            var result = await OrderStatusServices.GetListOfOrderMaster(USER_ID);
            if (result != null && result.Any())
            {
                var order = result.FirstOrDefault(x =>
                    x.ORDER_ID > 0 &&
                    x.ORDER_STATUS != 17);

                if (order != null)
                {
                    ORDER_ID = order.ORDER_ID;

                    ORDER_STATUS = order.ORDER_STATUS;

                    ShowOrderPopup = true;
                }
                else
                {
                    ShowOrderPopup = false;
                }
            }

            var cartMaster = await CartMasterViewServices.GetCART_Master_ById(USER_ID);

            if (cartMaster != null && cartMaster.Any())
            {
                CART_ID = cartMaster.First().CART_ID;
            }

            StateHasChanged();
        }

        public int CartCount { get; set; }
        public string SearchText { get; set; } = "";
        private async Task SearchRestaurants(ChangeEventArgs e)
        {
            SearchText = e.Value?.ToString();

            //await RestaurantList(SelectedRestaurantTypeId, SearchText);

            await RestaurantList(SelectedRestaurantTypeId);
        }
        //public async Task RestaurantList(int RESTAURANT_TYPE_ID, string SearchText = "0")
        //{
        //    GridData = new List<RestaurantUserViewModels>();
        //    RestaurantImages = new Dictionary<int, List<string>>();

        //    var result = await RestaurantUserServices
        //        .GetListBy_TypeId_Restaurentmaster(RESTAURANT_TYPE_ID, SearchText);

        //    if (result != null)
        //    {
        //        GridData = result.ToList();

        //        var tasks = result.Select(async item =>
        //        {
        //            var menuItems = await RestaurantItemsServices.GETLIST_RESTAURANT_MENU_ITEM(item.RESTAURANT_ID, item.USER_ID);

        //            if (menuItems != null)
        //            {
        //                return new
        //                {
        //                    item.RESTAURANT_ID,
        //                    //Images = menuItems
        //                    //    .Where(x => !string.IsNullOrEmpty(x.ITEM_IMAGE))
        //                    //    .Select(x => x.ITEM_IMAGE)
        //                    //    .ToList()
        //                    Images = menuItems
        //                    .Where(x => !string.IsNullOrEmpty(x.ITEM_IMAGE))
        //                    .Select(x => x.ITEM_IMAGE)
        //                    .Take(3)
        //                    .ToList()
        //                };
        //            }

        //            return null;
        //        });

        //        var results = await Task.WhenAll(tasks);

        //        foreach (var r in results)
        //        {
        //            if (r != null)
        //                RestaurantImages[r.RESTAURANT_ID] = r.Images;
        //        }
        //    }

        //    StateHasChanged();
        //}

        public async Task UserCategoryList()
        {
            CatListData = new List<UserCategoryMasterViewModels>();
            var result = await UserCategoryMasterServices.GetListOf_Ad_FD_CATEGORY_MASTER();
            if (result != null)
            {
                foreach (var item in result)
                {

                    CatListData.Add(new UserCategoryMasterViewModels()
                    {
                        CATEGORY_ID = item.CATEGORY_ID,
                        CATEGORY_NAME = item.CATEGORY_NAME,
                        CATEGORY_ICON = item.CATEGORY_ICON,
                        DESCRIPTION = item.DESCRIPTION,

                    });
                }

            }
            StateHasChanged();
        }

        public async Task RestaurantTypeList()
        {

            TypeListData = new List<RestaurantTypeMasterViewModels>();
            var result = await RestaurantTypeMasterServices.GETLIST_RESTAURANT_TYPE();
            if (result != null)
            {
                foreach (var item in result)
                {

                    TypeListData.Add(new RestaurantTypeMasterViewModels()
                    {
                        RESTAURANT_TYPE_ID = item.RESTAURANT_TYPE_ID,
                        TYPE_NAME = item.TYPE_NAME,
                        DESCRIPTION = item.DESCRIPTION,
                        USER_ID = item.USER_ID,

                    });
                }

                await RestaurantList(SelectedRestaurantTypeId);
            }
            StateHasChanged();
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

        public void GoToFoodTracking()
        {
            var ParaId2 = EncodeAndDecode.EncodeTo64(Convert.ToString(ORDER_ID));

            NavigationManager.NavigateTo($"/FoodTrack/{ParaId2}");
        }
        public void GoToPage()
        {
            NavigationManager.NavigateTo("/Reviews");
        }
        public void Back()
        {
            NavigationManager.NavigateTo("/FoodDashboard");
        }

        public void GoToSelectedHotal(int RESTAURANT_ID)
        {

            if (SelectedRestaurantTypeId == 0)
            {
                SelectedRestaurantTypeId = 1;
            }


            var ParaId = EncodeAndDecode.EncodeTo64(Convert.ToString(RESTAURANT_ID));
            var Addres_Id = EncodeAndDecode.EncodeTo64(Convert.ToString(AddressId));
            var Rtypeid = EncodeAndDecode.EncodeTo64(Convert.ToString(SelectedRestaurantTypeId));

            NavigationManager.NavigateTo($"/SelectedHotel/{ParaId}/{Addres_Id}/{Rtypeid}");

            //NavigationManager.NavigateTo($"/SelectedHotel/{RESTAURANT_ID}");
        }

        public async Task GoToMess_hOMEList(int Id)
        {
            if (Id == 2)
            {
                var MessHomeId = EncodeAndDecode.EncodeTo64(Convert.ToString(Id));
                var Addres_Id = EncodeAndDecode.EncodeTo64(Convert.ToString(AddressId));

                NavigationManager.NavigateTo($"MessServices/{MessHomeId}/{Addres_Id}");
            }
            else if (Id == 3)
            {

                var MessHomeId = EncodeAndDecode.EncodeTo64(Convert.ToString(Id));
                var Addres_Id = EncodeAndDecode.EncodeTo64(Convert.ToString(AddressId));

                NavigationManager.NavigateTo($"MessServices/{MessHomeId}/{Addres_Id}");
            }
        }




        public async Task GoToSaveAddress()
        {
            var BparaId = EncodeAndDecode.EncodeTo64(FLBack.ToString());
            var RestId = EncodeAndDecode.EncodeTo64(Convert.ToString(0));
            var Rtypeid = EncodeAndDecode.EncodeTo64(Convert.ToString(0));
            var CouponId = EncodeAndDecode.EncodeTo64(Convert.ToString(0));
            var CartParaId = EncodeAndDecode.EncodeTo64(Convert.ToString(0));
            var Address_Id = EncodeAndDecode.EncodeTo64(Convert.ToString(AddressId));
            NavigationManager.NavigateTo($"/Locations/{BparaId}/{RestId}/{CouponId}/{Rtypeid}/{CartParaId}/{Address_Id}");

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


        public async Task CartList(int User_Id)
        {
            GridDataCart = new List<CartItemsViewModels>();

            var result = await CartMasterViewServices.GetCART_ITEMSById(User_Id);

            if (result != null)
            {
                foreach (var item in result)
                {
                    GridDataCart.Add(new CartItemsViewModels()
                    {
                        CART_ITEM_ID = item.CART_ITEM_ID,
                        CART_ID = item.CART_ID,
                        ITEM_ID = item.ITEM_ID,
                        VARIANT_ID = item.VARIANT_ID,
                        QUANTITY = item.QUANTITY,
                        ITEM_PRICE = item.ITEM_PRICE,
                        ITEM_TOTAL = item.ITEM_TOTAL,
                        ITEM_NAME = item.ITEM_NAME,
                        RestIdCartReplace = item.RestIdCartReplace

                        // ✅ map remaining properties if any
                    });
                }
            }

            StateHasChanged();
        }

        public int RestIdCartValue => GridDataCart?.FirstOrDefault()?.RestIdCartReplace ?? 0;

        public async void HandleSubmit()
        {
            var ParaId = EncodeAndDecode.EncodeTo64(Convert.ToString(RestIdCartValue));
            var CouponId = EncodeAndDecode.EncodeTo64(Convert.ToString(0));
            var Addres_Id = EncodeAndDecode.EncodeTo64(Convert.ToString(AddressId));
            var Rtypeid = EncodeAndDecode.EncodeTo64(Convert.ToString(0));
            var CartParaId = EncodeAndDecode.EncodeTo64(GotoViewCart.ToString());

            NavigationManager.NavigateTo($"/ViewCart/{ParaId}/{CouponId}/{Addres_Id}/{Rtypeid}/{CartParaId}");
        }



        public string CartRestaurantName =>
    GridData?
    .FirstOrDefault(x => x.RESTAURANT_ID == RestIdCartValue)
    ?.RESTAURANT_NAME ?? "";



        public void openclearcarpopupdiloag()
        {
            clearcarpopupdiloag = true;
        }
        public void close()
        {
            clearcarpopupdiloag = false;
        }


        public async Task Profile()
        {
            var Addres_Id = EncodeAndDecode.EncodeTo64(Convert.ToString(AddressId));

            NavigationManager.NavigateTo($"/Profile/{Addres_Id}");

        }

        #region Filters

        public int SelectedCategoryId = 0;

        public string SelectedFilterValue = "";
        public string TempFilterValue = "";
        public bool HasSelectedFilter =>
    !string.IsNullOrEmpty(SelectedFilterValue);
        public int PageNumber = 1;

        public int PageSize = 20;

        public bool IsLoading = false;
        public bool IsFirstLoading = true;

        public bool HasMoreData = true;

        public decimal UserLatitude = 0;

        public decimal UserLongitude = 0;

        private DotNetObjectReference<FoodDashboard>? objRef;

        public async Task LoadFilters()
        {
            FilterMasterList =
            (await FilterServices.GET_FILTER_MASTER()).ToList();

            foreach (var master in FilterMasterList)
            {
                var items = await FilterServices.GET_FILTER_ITEMS
                (
                    master.FILTER_MASTER_ID
                );

                FilterItemsDictionary[master.FILTER_MASTER_ID]
                =
                items.ToList();
            }

            StateHasChanged();
        }



        public async Task RestaurantList(int RESTAURANT_TYPE_ID,bool IsScroll = false)
        {
            if (IsLoading)
                return;

            IsLoading = true;

            if (!IsScroll)
            {
                PageNumber = 1;

                GridData = new List<RestaurantUserViewModels>();

                RestaurantImages = new Dictionary<int, List<string>>();

                HasMoreData = true;
            }

            var result =
            await RestaurantUserServices .Get_FILTER_LIST_Restaurentmaster( 1,SearchText ?? "", SelectedCategoryId, SelectedFilterValue ?? "",

                UserLatitude,

                UserLongitude,

                PageNumber,

                PageSize
            );

            if (result != null && result.Any())
            {
                GridData.AddRange(result);

                var tasks = result.Select(async item =>
                {
                    var menuItems =
                    await RestaurantItemsServices
                    .GETLIST_RESTAURANT_MENU_ITEM
                    (
                        item.RESTAURANT_ID,
                        item.USER_ID
                    );

                    if (menuItems != null)
                    {
                        return new
                        {
                            item.RESTAURANT_ID,

                            Images = menuItems
                            .Where(x => !string.IsNullOrEmpty(x.ITEM_IMAGE))
                            .Select(x => x.ITEM_IMAGE)
                            .Take(3)
                            .ToList()
                        };
                    }

                    return null;
                });

                var results = await Task.WhenAll(tasks);

                foreach (var r in results)
                {
                    if (r != null)
                    {
                        RestaurantImages[r.RESTAURANT_ID] = r.Images;
                    }
                }

                if (result.Count < PageSize)
                {
                    HasMoreData = false;
                }
            }
            else
            {
                HasMoreData = false;
            }

            IsLoading = false;

            IsFirstLoading = false;

            StateHasChanged();
        }

        public async Task SelectCategory(int CATEGORY_ID)
        {
            if (SelectedCategoryId == CATEGORY_ID)
            {
                SelectedCategoryId = 0;
            }
            else
            {
                SelectedCategoryId = CATEGORY_ID;
            }

            await RestaurantList(SelectedRestaurantTypeId);
        }

public async Task ApplyFilter(string FILTER_VALUE)
{
    if (SelectedFilterValue == FILTER_VALUE)
    {
        SelectedFilterValue = "";
    }
    else
    {
        SelectedFilterValue = FILTER_VALUE;
    }

    await RestaurantList(SelectedRestaurantTypeId);
}
        public async Task ClearFilters()
        {
            SelectedCategoryId = 0;

            SelectedFilterValue = "";

            TempFilterValue = "";

            SearchText = "";

            await RestaurantList(SelectedRestaurantTypeId);
        }

        [JSInvokable]

        public async Task LoadMoreRestaurants()
        {
            if (!HasMoreData)
                return;

            PageNumber++;

            await RestaurantList
            (
                SelectedRestaurantTypeId,
                true
            );
        }

        public async Task HandleFilterButton()
        {
            if (HasSelectedFilter)
            {
                await ClearFilters();
            }
        }

        public async Task ApplySelectedFilter()
        {
            SelectedFilterValue = TempFilterValue;

            await RestaurantList(SelectedRestaurantTypeId);
        }
        #endregion

        private string GetDeliveryTime(decimal distanceKm)
        {
            // DEFAULT PREPARATION TIME
            int preparationTime = 20;

            // APPROX BIKE SPEED
            decimal avgSpeedKmPerHour = 25;

            // TRAVEL TIME
            decimal travelMinutes =
                distanceKm > 0
                ? (distanceKm / avgSpeedKmPerHour) * 60
                : 5;

            int totalMinutes =
                preparationTime +
                Convert.ToInt32(Math.Ceiling(travelMinutes));

            int minTime = totalMinutes;
            int maxTime = totalMinutes + 5;

            return $"{minTime}-{maxTime} min";
        }
    }
}




