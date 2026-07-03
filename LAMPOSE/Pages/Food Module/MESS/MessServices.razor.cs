using LAMPOSE.Services.FoodServices;
using LAMPOSE.Utilities;
using LAMPOSE.ViewModels.FoodViewModels;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Blazored.LocalStorage;
using LAMPOSE.ViewModels.CommonViewModels;
namespace LAMPOSE.Pages.Food_Module.MESS
{
    public partial class MessServices
    {

        RestaurantUserViewModels RestaurantVm = new RestaurantUserViewModels();
        //public List<CommonProcsViewModels> GridData = new List<CommonProcsViewModels>();
        public List<RestaurantItemsViewModels> Itemlst = new List<RestaurantItemsViewModels>();
        [Inject] IRestaurantItemsServices RestaurantItemsServices { get; set; }
        public List<RestaurantUserViewModels> GridData = new List<RestaurantUserViewModels>();

        public List<RestaurantTypeMasterViewModels> TypeListData = new List<RestaurantTypeMasterViewModels>();
        public Dictionary<int, List<string>> RestaurantImages = new();
        public UserAddressViewModel SelectedAddress = new();

        public Dictionary<int, List<FilterItemsViewModel>> FilterItemsDictionary = new();
        [Inject] IFilterServices FilterServices { get; set; }
        [Inject] IRestaurantUserServices RestaurantUserServices { get; set; }
        [Inject] IRestaurantTypeMasterServices RestaurantTypeMasterServices { get; set; }
        [Inject]  ILocalStorageService localStorage { get; set; }

        [Inject]  public IJSRuntime JS { get; set; }
        [Inject] public NavigationManager NavigationManager { get; set; }
        [Parameter] public string MessHomeId { get; set; }
        public int mesHomId { get; set; }
        [Parameter] public string Addres_Id { get; set; }

        public int AddressId;

        public List<FilterMasterViewModel> FilterMasterList = new();
        protected override async Task OnInitializedAsync()
        {
            mesHomId = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(MessHomeId));
            AddressId = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(Addres_Id));

            await Task.WhenAll(LoadFilters(), RestaurantList(mesHomId));
        }
        //public async Task RestaurantList(int RESTAURANT_TYPE_ID)
        //{

        //    GridData = new List<RestaurantUserViewModels>();
        //    var result = await RestaurantUserServices.GetListBy_TypeId_Restaurentmaster(RESTAURANT_TYPE_ID);
        //    if (result != null)
        //    {
        //        foreach (var item in result)
        //        {

        //            GridData.Add(new RestaurantUserViewModels()
        //            {
        //                RESTAURANT_ID = item.RESTAURANT_ID,
        //                USER_ID = item.USER_ID,
        //                GROUP_ID = item.GROUP_ID,
        //                RESTAURANT_CODE = item.RESTAURANT_CODE,
        //                RESTAURANT_NAME = item.RESTAURANT_NAME,
        //                RESTAURANT_TYPE_ID = item.RESTAURANT_TYPE_ID,
        //                CONTACT_PERSON = item.CONTACT_PERSON,
        //                GST_NUMBER = item.GST_NUMBER,
        //                FSSAI_LICENSE = item.FSSAI_LICENSE,
        //                OPENING_TIME = item.OPENING_TIME,
        //                CLOSING_TIME = item.CLOSING_TIME,
        //                IS_OPEN = item.IS_OPEN,
        //                IS_VERIFIED = item.IS_VERIFIED,
        //                VERIFIED_DATE = item.VERIFIED_DATE,
        //                VERIFIED_BY = item.VERIFIED_BY,
        //                AVERAGE_RATING = item.AVERAGE_RATING,
        //                TOTAL_REVIEWS = item.TOTAL_REVIEWS,
        //                TOTAL_ORDERS = item.TOTAL_ORDERS,
        //                MIN_PRICE = item.MIN_PRICE,
        //                MAX_PRICE = item.MAX_PRICE,
        //                DELIVERY_RADIUS_KM = item.DELIVERY_RADIUS_KM,
        //                MIN_ORDER_VALUE = item.MIN_ORDER_VALUE,
        //                SUPPORTS_SUBSCRIPTION = item.SUPPORTS_SUBSCRIPTION,
        //                SUPPORTS_DINE_IN = item.SUPPORTS_DINE_IN,
        //                PAN = item.PAN,
        //                ZoneId = item.ZoneId,
        //                PhoneNumber = item.PhoneNumber,
        //                Email = item.Email,
        //                AddressLine1 = item.AddressLine1,
        //                AddressLine2 = item.AddressLine2,
        //                City = item.City,
        //                State = item.State,
        //                PinCode = item.PinCode,
        //                Latitude = item.Latitude,
        //                Longitude = item.Longitude,
        //                PackagingCharges = item.PackagingCharges,
        //                TotalRatings = item.TotalRatings,
        //                WhatsApp_Number = item.WhatsApp_Number,
        //                CUISINE_ID = item.CUISINE_ID,
        //                IS_SUBMIT = item.IS_SUBMIT

        //            });
        //        }

        //    }
        //    StateHasChanged();
        //}

        public string SearchText { get; set; } = "";
        private async Task SearchRestaurants(ChangeEventArgs e)
        {
            SearchText = e.Value?.ToString();

            await RestaurantList(mesHomId);
        }
        //public async Task RestaurantList(int RESTAURANT_TYPE_ID, string SearchText = "0")
        //{
        //    GridData = new List<RestaurantUserViewModels>();
        //    RestaurantImages = new Dictionary<int, List<string>>();

        //    var result = await RestaurantUserServices.GetListBy_TypeId_Restaurentmaster(RESTAURANT_TYPE_ID, SearchText);

        //    if (result != null)
        //    {
        //        foreach (var item in result)
        //        {
        //            GridData.Add(item);

        //            // 🔥 Load images for each restaurant
        //            var menuItems = await RestaurantItemsServices
        //                .GETLIST_RESTAURANT_MENU_ITEM(item.RESTAURANT_ID, item.USER_ID,"");

        //            if (menuItems != null)
        //            {
        //                RestaurantImages[item.RESTAURANT_ID] = menuItems
        //                    .Where(x => !string.IsNullOrEmpty(x.ITEM_IMAGE))
        //                    .Select(x => x.ITEM_IMAGE)
        //                    .ToList();
        //            }
        //        }
        //    }

        //    StateHasChanged();
        //}


        public async Task RestaurantItemsList(int RESTAURANT_ID, int USER_ID)
        {
            Itemlst = new List<RestaurantItemsViewModels>();
            var result = await RestaurantItemsServices.GETLIST_RESTAURANT_MENU_ITEM(RESTAURANT_ID, USER_ID,"");
            if (result != null)
            {
                foreach (var item in result)
                {

                    Itemlst.Add(new RestaurantItemsViewModels()
                    {
                        MENU_ITEM_ID = item.MENU_ITEM_ID,
                        RESTAURANT_ID = item.RESTAURANT_ID,
                        ITEM_NAME = item.ITEM_NAME,
                        ITEM_DESCRIPTION = item.ITEM_DESCRIPTION,
                        CATEGORY_ID = item.CATEGORY_ID,
                        FOOD_TYPE_ID = item.FOOD_TYPE_ID,
                        BASE_PRICE = item.BASE_PRICE,
                        DISCOUNT_PRICE = item.DISCOUNT_PRICE,
                        DISCOUNT_PERCENT = item.DISCOUNT_PERCENT,
                        PREP_TIME_MINUTES = item.PREP_TIME_MINUTES,
                        IS_AVAILABLE = item.IS_AVAILABLE,
                        IS_BESTSELLER = item.IS_BESTSELLER,
                        IS_RECOMMENDED = item.IS_RECOMMENDED,
                        AVERAGE_RATING = item.AVERAGE_RATING,
                        TOTAL_REVIEWS = item.TOTAL_REVIEWS,
                        ITEM_IMAGE = item.ITEM_IMAGE,
                        DISPLAY_ORDER = item.DISPLAY_ORDER,
                        ACTIVE = item.ACTIVE,
                        STATUS = item.STATUS,
                        CREATED_DATE = item.CREATED_DATE,
                        UPDATED_DATE = item.UPDATED_DATE,
                        CREATED_BY = item.CREATED_BY,
                        UPDATED_BY = item.UPDATED_BY,
                        SellingPrice = item.SellingPrice,
                        SpiceLevel = item.SpiceLevel,
                        ServesCount = item.ServesCount,
                        PreparationTimeMin = item.PreparationTimeMin,
                        CalorieCount = item.CalorieCount,
                        AverageRating = item.AverageRating,
                        TotalRatings = item.TotalRatings,
                        TotalOrders = item.TotalOrders,
                        SortOrder = item.SortOrder,
                        TAG_ID = item.TAG_ID,
                        CUISINE_ID = item.CUISINE_ID,
                        QUANTITY = item.QUANTITY,
                        ITEM_PRICE = item.ITEM_PRICE
                    });
                }

            }
            StateHasChanged();
        }
       
        public void GoToSelectedHotal(int RestaurentId)
        {

            var ParaId = EncodeAndDecode.EncodeTo64(Convert.ToString(RestaurentId));
            var Addres_Id = EncodeAndDecode.EncodeTo64(Convert.ToString(AddressId));
            var Rtypeid = EncodeAndDecode.EncodeTo64(Convert.ToString(mesHomId));
            NavigationManager.NavigateTo($"/SelectedHotel/{ParaId}/{Addres_Id}/{Rtypeid}");

            //NavigationManager.NavigateTo($"/SelectedHotel/{RESTAURANT_ID}");
        }


        public async Task GoBack()
        {
            var Addres_Id = EncodeAndDecode.EncodeTo64(Convert.ToString(AddressId));
            NavigationManager.NavigateTo($"/FoodDashboard/{Addres_Id}");
        }
        void GoToMessDetails(int MessId)
        {
            var ParaId = EncodeAndDecode.EncodeTo64(Convert.ToString(MessId));
            var Addres_Id = EncodeAndDecode.EncodeTo64(Convert.ToString(AddressId));
            var Rtypeid = EncodeAndDecode.EncodeTo64(Convert.ToString(mesHomId));
            NavigationManager.NavigateTo($"/MessDetails/{ParaId}/{Addres_Id}/{Rtypeid}");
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

        private DotNetObjectReference<MessServices>? objRef;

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



        public async Task RestaurantList(int RESTAURANT_TYPE_ID, bool IsScroll = false)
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
            await RestaurantUserServices.Get_FILTER_LIST_Restaurentmaster(RESTAURANT_TYPE_ID, SearchText ?? "", SelectedCategoryId, SelectedFilterValue ?? "",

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

            await RestaurantList(mesHomId);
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

            await RestaurantList(mesHomId);
        }
        public async Task ClearFilters()
        {
            SelectedCategoryId = 0;

            SelectedFilterValue = "";

            TempFilterValue = "";

            SearchText = "";

            await RestaurantList(mesHomId);
        }

        [JSInvokable]

        public async Task LoadMoreRestaurants()
        {
            if (!HasMoreData)
                return;

            PageNumber++;

            await RestaurantList
            (
                mesHomId,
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

            await RestaurantList(mesHomId);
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
