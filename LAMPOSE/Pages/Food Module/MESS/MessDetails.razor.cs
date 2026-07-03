using Blazored.LocalStorage;
using LAMPOSE.Services.FoodServices;
using LAMPOSE.Utilities;
using LAMPOSE.ViewModels.FoodViewModels;
using Microsoft.AspNetCore.Components;

namespace LAMPOSE.Pages.Food_Module.MESS
{
    public partial class MessDetails
    {
        RestaurantUserViewModels RestaurantVm = new RestaurantUserViewModels();

        //[Inject] IUserCategoryMasterServices UserCategoryMasterServices { get; set; }
        //public List<UserCategoryMasterViewModels> CatListData = new List<UserCategoryMasterViewModels>();
        public List<RestaurantItemsViewModels> Itemlst = new List<RestaurantItemsViewModels>();
        [Inject] IRestaurantItemsServices RestaurantItemsServices { get; set; }
        [Inject] NavigationManager Navigation { get; set; }
        [Inject] IRestaurantUserServices RestaurantUserServices { get; set; }

        [Inject] ILocalStorageService localStorage { get; set; }
        [Parameter] public string ParaId { get; set; }
        //protected override async Task OnInitializedAsync()
        //{
        //    if (RestaurantId > 0)
        //    {
        //        await RestaurantItemsList(RestaurantId, 0);
        //    }

        //}
        [Parameter] public string Addres_Id { get; set; }
        [Parameter] public string Rtypeid { get; set; }
        //[Parameter] public string MessHomeId { get; set; }
        //public int mesHomId;
        public int AddressId;
        public int USER_ID { get; set; }
        public int MessId { get; set; }
        public int RestaurentTypeId { get; set; }
        protected override async Task OnInitializedAsync()
        {

            var token = await localStorage.GetItemAsync<string>("Lampose.Stay.Food.User_token");
            USER_ID = JwtHelper.GetUserId(token);
            AddressId = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(Addres_Id));
            RestaurentTypeId = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(Rtypeid));
            MessId = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(ParaId));
            await RestaurantItemsList(MessId, USER_ID);
            await Restaurant_ByID(MessId);
        }

        //public async Task UserCategoryList()
        //{
        //    CatListData = new List<UserCategoryMasterViewModels>();
        //    var result = await UserCategoryMasterServices.GetListOf_Ad_FD_CATEGORY_MASTER();
        //    if (result != null)
        //    {
        //        foreach (var item in result)
        //        {

        //            CatListData.Add(new UserCategoryMasterViewModels()
        //            {
        //                CATEGORY_ID = item.CATEGORY_ID,
        //                CATEGORY_NAME = item.CATEGORY_NAME,
        //                CATEGORY_ICON = item.CATEGORY_ICON,
        //                DESCRIPTION = item.DESCRIPTION,

        //            });
        //        }

        //    }
        //    StateHasChanged();
        //}

        public async Task RestaurantItemsList(
    int RESTAURANT_ID,
    int USER_ID,
    string searchText = "0",
    int FOOD_TYPE_ID = 0)
        {
            Itemlst = new List<RestaurantItemsViewModels>();

            var result = await RestaurantItemsServices.GETLIST_RESTAURANT_MENU_ITEM(
                RESTAURANT_ID,
                USER_ID,
                searchText,
                FOOD_TYPE_ID);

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



        public async Task Restaurant_ByID(int RESTAURANT_ID)
        {

            var result = await RestaurantUserServices.Restaurant_ByID(RESTAURANT_ID);
            if (result != null)
            {
                RestaurantVm = result;

            }

            StateHasChanged();
        }


        public async Task Back()
        {
            var MessHomeId = EncodeAndDecode.EncodeTo64(Convert.ToString(RestaurentTypeId));
            //var MessHomeId = EncodeAndDecode.EncodeTo64(Convert.ToString(mesHomId));
            var Addres_Id = EncodeAndDecode.EncodeTo64(Convert.ToString(AddressId));
            Navigation.NavigateTo($"/MessServices/{MessHomeId}/{Addres_Id}");
        }
        public List<RestaurantItemsViewModels> BreakfastItems =>
           Itemlst.Where(x => x.CATEGORY_ID == 13).ToList();

        // Lunch
        public List<RestaurantItemsViewModels> LunchItems =>
            Itemlst.Where(x => x.CATEGORY_ID == 14).ToList();

        // Dinner
        public List<RestaurantItemsViewModels> DinnerItems =>
            Itemlst.Where(x => x.CATEGORY_ID == 15).ToList();
    
     public async Task ChoosePlan()
        {
            var ParaId = EncodeAndDecode.EncodeTo64(Convert.ToString(MessId));
            var RTypeId = EncodeAndDecode.EncodeTo64(Convert.ToString(RestaurentTypeId));
            var Addres_Id = EncodeAndDecode.EncodeTo64(Convert.ToString(AddressId));
            Navigation.NavigateTo($"/ChoosePlan/{ParaId}/{RTypeId}/{Addres_Id}");
        }

    }
}




