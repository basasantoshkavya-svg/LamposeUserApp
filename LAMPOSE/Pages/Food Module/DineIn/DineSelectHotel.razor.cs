using LAMPOSE.Services.FoodServices;
using LAMPOSE.Utilities;
using LAMPOSE.ViewModels.FoodViewModels;
using Microsoft.AspNetCore.Components;

namespace LAMPOSE.Pages.Food_Module.DineIn
{
    public partial class DineSelectHotel
    {
        RestaurantUserViewModels RestaurantVm = new RestaurantUserViewModels();
        public List<RestaurantTypeMasterViewModels> TypeListData = new List<RestaurantTypeMasterViewModels>();

        public List<RestaurantItemsViewModels> Itemlst = new List<RestaurantItemsViewModels>();

        public List<RestaurantUserViewModels> GridData = new List<RestaurantUserViewModels>();
        public Dictionary<int, List<string>> RestaurantImages = new();

        [Inject] IRestaurantTypeMasterServices RestaurantTypeMasterServices { get; set; }
        [Inject] IRestaurantUserServices RestaurantUserServices { get; set; }
        [Inject] IRestaurantItemsServices RestaurantItemsServices { get; set; }
        [Inject] public NavigationManager NavigationManager { get; set; }
        protected override async Task OnInitializedAsync()
        {

            await RestaurantTypeList();
            var defaultType = TypeListData.FirstOrDefault(x => x.RESTAURANT_TYPE_ID == 1);

            if (defaultType != null)
            {
                await RestaurantList(defaultType.RESTAURANT_TYPE_ID);
            }
        }
        //public async Task RestaurantList(int RESTAURANT_TYPE_ID)
        //{

        //    GridData = new List<RestaurantUserViewModels>();
        //    var result = await RestaurantUserServices.GetListBy_TypeId_Restaurentmaster(RESTAURANT_TYPE_ID);
        //    if (result != null)
        //    {
        //        foreach (var item in result.Where(x => x.SUPPORTS_DINE_IN == 1))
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



        public async Task RestaurantList(int RESTAURANT_TYPE_ID)
        {
            GridData = new List<RestaurantUserViewModels>();
            RestaurantImages = new Dictionary<int, List<string>>();

            var result = await RestaurantUserServices.GetListBy_TypeId_Restaurentmaster(RESTAURANT_TYPE_ID,"");

            if (result != null)
            {
                foreach (var item in result.Where(x => x.SUPPORTS_DINE_IN == 1))
                {
                    // ✅ Add restaurant
                    GridData.Add(new RestaurantUserViewModels()
                    {
                        RESTAURANT_ID = item.RESTAURANT_ID,
                        USER_ID = item.USER_ID,
                        GROUP_ID = item.GROUP_ID,
                        RESTAURANT_CODE = item.RESTAURANT_CODE,
                        RESTAURANT_NAME = item.RESTAURANT_NAME,
                        RESTAURANT_TYPE_ID = item.RESTAURANT_TYPE_ID,
                        CONTACT_PERSON = item.CONTACT_PERSON,
                        GST_NUMBER = item.GST_NUMBER,
                        FSSAI_LICENSE = item.FSSAI_LICENSE,
                        OPENING_TIME = item.OPENING_TIME,
                        CLOSING_TIME = item.CLOSING_TIME,
                        IS_OPEN = item.IS_OPEN,
                        IS_VERIFIED = item.IS_VERIFIED,
                        VERIFIED_DATE = item.VERIFIED_DATE,
                        VERIFIED_BY = item.VERIFIED_BY,
                        AVERAGE_RATING = item.AVERAGE_RATING,
                        TOTAL_REVIEWS = item.TOTAL_REVIEWS,
                        TOTAL_ORDERS = item.TOTAL_ORDERS,
                        MIN_PRICE = item.MIN_PRICE,
                        MAX_PRICE = item.MAX_PRICE,
                        DELIVERY_RADIUS_KM = item.DELIVERY_RADIUS_KM,
                        MIN_ORDER_VALUE = item.MIN_ORDER_VALUE,
                        SUPPORTS_SUBSCRIPTION = item.SUPPORTS_SUBSCRIPTION,
                        SUPPORTS_DINE_IN = item.SUPPORTS_DINE_IN,
                        PAN = item.PAN,
                        ZoneId = item.ZoneId,
                        PhoneNumber = item.PhoneNumber,
                        Email = item.Email,
                        AddressLine1 = item.AddressLine1,
                        AddressLine2 = item.AddressLine2,
                        City = item.City,
                        State = item.State,
                        PinCode = item.PinCode,
                        Latitude = item.Latitude,
                        Longitude = item.Longitude,
                        PackagingCharges = item.PackagingCharges,
                        TotalRatings = item.TotalRatings,
                        WhatsApp_Number = item.WhatsApp_Number,
                        CUISINE_ID = item.CUISINE_ID,
                        IS_SUBMIT = item.IS_SUBMIT
                    });

                    // 🔥 Load images for THIS restaurant
                    var menuItems = await RestaurantItemsServices
                        .GETLIST_RESTAURANT_MENU_ITEM(item.RESTAURANT_ID, item.USER_ID, null);

                    if (menuItems != null)
                    {
                        RestaurantImages[item.RESTAURANT_ID] = menuItems
                            .Where(x => !string.IsNullOrEmpty(x.ITEM_IMAGE))
                            .Select(x => x.ITEM_IMAGE)
                            .ToList();
                    }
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

            }
            StateHasChanged();
        }


        public void BookTable(int RESTAURANT_ID)
        {

            var ParaId = EncodeAndDecode.EncodeTo64(Convert.ToString(RESTAURANT_ID));
            NavigationManager.NavigateTo($"/BookTable/{ParaId}");

            //NavigationManager.NavigateTo($"/SelectedHotel/{RESTAURANT_ID}");
        }
       

    }
}
