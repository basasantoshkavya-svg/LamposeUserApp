using Blazored.LocalStorage;
using Blazored.Toast.Services;
using LAMPOSE.Services.FoodServices;
using LAMPOSE.Services.StayInServices;
using LAMPOSE.Utilities;
using LAMPOSE.ViewModels.FoodViewModels;
using Microsoft.AspNetCore.Components;
using System;

namespace LAMPOSE.Pages.Food_Module
{
    public partial class SelectedHotel
    {
        RestaurantItemsViewModels RestaurantItemsVm = new RestaurantItemsViewModels();
        RestaurantUserViewModels RestaurantVm = new RestaurantUserViewModels();
        public List<CartItemsViewModels> CartItemsList = new List<CartItemsViewModels>();
        public List<RestaurantItemsViewModels> GridData = new List<RestaurantItemsViewModels>();
        CartItemsViewModels cartItemsViewModels = new CartItemsViewModels();
        objCartItemsViewModels objcartItemVm = new objCartItemsViewModels();
        CartMasterViewModels cartmasterVm = new CartMasterViewModels();



        [Inject] IRestaurantItemsServices RestaurantItemsServices { get; set; }
        [Inject] IRestaurantUserServices RestaurantUserServices { get; set; }
        [Inject] public NavigationManager NavigationManager { get; set; }
        [Inject] public ICartMasterViewServices CartMasterViewServices { get; set; }
        [Inject] ILocalStorageService localStorage { get; set; }
        [Parameter] public string ParaId { get; set; }
        [Parameter] public string Rtypeid { get; set; }
        public int RestTypeId;
        public int Id { get; set; }
        public int User_Id ;
        public bool ReplaseCartDialog { get; set; }
        [Parameter] public string Addres_Id { get; set; }
        int GotoViewCart = 2;
        public int AddressId;
        public int MENU_ITEM_ID { get; set; }

        public bool VegToggle = false;

        public bool NonVegToggle = false;

        public int SelectedFoodTypeId = 0;
        string _searchText = string.Empty;

        //public string SearchText
        //{
        //    get => _searchText;
        //    set
        //    {
        //        var newValue = string.IsNullOrWhiteSpace(value) ? "" : value.Trim();

        //        if (_searchText == newValue)
        //            return;

        //        _searchText = newValue;
        //        _ = OnSearch();
        //    }
        //}
        //async Task OnSearch()
        //{
        //    await RestaurantItemsList(Id, User_Id, SearchText);
        //}

        protected override async Task OnInitializedAsync()
        {
            var token = await localStorage.GetItemAsync<string>("Lampose.Stay.Food.User_token");
            User_Id = JwtHelper.GetUserId(token);
           
            AddressId = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(Addres_Id));
            RestTypeId = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(Rtypeid));

            Id = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(ParaId));  //Restaurant_Id
            await LoadCartMaster();
            await RestaurantItemsList(Id, User_Id);
            await ItemById(MENU_ITEM_ID);
            await RestaurantById(Id);
        }

        public string SearchText { get; set; }
        public async Task OnSearch(ChangeEventArgs e)
        {
            SearchText = null;
            GridData = new List<RestaurantItemsViewModels>();
            StateHasChanged();
            var searchText = e.Value.ToString();
            if (String.IsNullOrWhiteSpace(searchText))
            {
                searchText = "0";
            }
            else
            {
                SearchText = searchText;
            }               
            await RestaurantItemsList(Id, User_Id, searchText);
            StateHasChanged();
        }

        #region HandleSubmit

        //public async Task HandleSubmit()
        //{
        //    try
        //    {
        //        // Take only items added to cart
        //        var CartVm = GridData
        //            .Where(x => x.QUANTITY > 0)
        //            .Select(x => new objCartItemsViewModels
        //            {
        //                CART_ITEM_ID = cartItemsViewModels.CART_ITEM_ID,          
        //                CART_ID = cartItemsViewModels.CART_ID,
        //                ITEM_ID = x.MENU_ITEM_ID,
        //                VARIANT_ID = 0,
        //                QUANTITY = x.QUANTITY,
        //                ITEM_PRICE = CartAmount,
        //                UNIT_ID = x.UNIT_ID
        //            })
        //            .ToList();

        //        if (!CartVm.Any())
        //            return;

        //        var result = await CartMasterViewServices.AddUpdateCart(cartmasterVm, CartVm);

        //        var ParaId = EncodeAndDecode.EncodeTo64(Convert.ToString(Id));
        //        NavigationManager.NavigateTo($"/ViewCart/{ParaId}");
        //    }
        //    catch (Exception ex)
        //    {
        //        throw (ex);
        //    }
        //}


        public async void HandleSubmit()
        {
            var ParaId = EncodeAndDecode.EncodeTo64(Convert.ToString(Id));
            var CouponId = EncodeAndDecode.EncodeTo64(Convert.ToString(0));
            var Addres_Id = EncodeAndDecode.EncodeTo64(Convert.ToString(AddressId));
            var Rtypeid = EncodeAndDecode.EncodeTo64(Convert.ToString(RestTypeId));
            var CartParaId = EncodeAndDecode.EncodeTo64(GotoViewCart.ToString());

            NavigationManager.NavigateTo($"/ViewCart/{ParaId}/{CouponId}/{Addres_Id}/{Rtypeid}/{CartParaId}");
        }



        #endregion

        //private async Task OnSearchChanged(ChangeEventArgs e)
        //{
        //    SearchText = e.Value?.ToString() ?? string.Empty;
        //    await RestaurantItemsList(Id, User_Id, SearchText);
        //}

        public async Task RestaurantItemsList
(
    int RESTAURANT_ID,
    int USER_ID,
    string searchText = "0"
)
        {
            GridData = new List<RestaurantItemsViewModels>();

            var result =
            await RestaurantItemsServices
            .GETLIST_RESTAURANT_MENU_ITEM
            (
                RESTAURANT_ID,
                USER_ID,
                searchText,
                SelectedFoodTypeId
            );

            if (result != null)
            {
                GridData = result.ToList();
            }

            StateHasChanged();
        }
        //public async Task RestaurantItemsList(int RESTAURANT_ID, int USER_ID, string searchText = "0")
        //{
        //    GridData = new List<RestaurantItemsViewModels>();
        //    var result = await RestaurantItemsServices.GETLIST_RESTAURANT_MENU_ITEM( RESTAURANT_ID, USER_ID, searchText);
        //    if (result != null)
        //    {
        //        GridData = result.ToList();

        //    }
        //    StateHasChanged();
        //}
        public void GoToPage()
        {
            NavigationManager.NavigateTo("/Reviews");
        }
       

        //private int Quantity = 0;
        //private void AddItem(RestaurantItemsViewModels item)
        //{
        //    item.Qty = 1;
        //}

        RestaurantItemsViewModels ReplaceItem = new RestaurantItemsViewModels();

        public async Task AddUpdateCart()
        {
            await CartMasterViewServices.AddUpdateCart(new CartMasterViewModels
            {
                USER_ID = User_Id,
                RESTAURANT_ID = ReplaceItem.RESTAURANT_ID,
                //UNIT_ID = ReplaceItem.UNIT_ID
            },
                  new List<objCartItemsViewModels>
                  {
                       new objCartItemsViewModels
                       {
                           ITEM_ID = ReplaceItem.MENU_ITEM_ID,
                           VARIANT_ID = 0,
                           QUANTITY = ReplaceItem.QUANTITY,
                           ITEM_PRICE = ReplaceItem.BASE_PRICE, // UNIT PRICE ONLY
                           //UNIT_ID = ReplaceItem.UNIT_ID
                       }
                  }
              );
            await RestaurantItemsList(Id, User_Id, "0");
            if (CART_ID == 0)
            {
                await LoadCartMaster();
            }
        }

        private async Task AddIncrease(RestaurantItemsViewModels item)
        {
            ReplaceItem = item;

            if (RestaurantIdForCartReplace != item.RESTAURANT_ID && RestaurantIdForCartReplace != 0)  /*&& RestaurantIdForCartReplace != 0*/
            {
                ReplaseCartDialog = true;
                return;
            }
            else
            {
                item.QUANTITY++;
                await AddUpdateCart();
            }

        }
        
        private int CART_ID = 0;
        public int RestaurantIdForCartReplace = 0;
        private async Task LoadCartMaster()
        {
            var cartMaster = await CartMasterViewServices.GetCART_Master_ById(User_Id);

            if (cartMaster != null && cartMaster.Any())
            {
                CART_ID = cartMaster.First().CART_ID;
                //RestaurantIdForCartReplace = cartMaster.First().RestIdCartReplace;
                RestaurantIdForCartReplace = cartMaster.First().RestIdCartReplace;
            }
            else
            {
                CART_ID = 0; // Cart not created yet
                RestaurantIdForCartReplace = 0;
            }
        }

        //private async Task  Increase(RestaurantItemsViewModels items)
        //{
        //    items.QUANTITY++;                 // ✅ FIX
        //    decimal totalPrice = items.QUANTITY * items.BASE_PRICE;
        //    await CartMasterViewServices.UPDATE_FD_CART_ITEMS(
        //        new CartItemsViewModels
        //        {
        //            USER_ID = User_Id,
        //            CART_ID = CART_ID,
        //            ITEM_ID = items.MENU_ITEM_ID,
        //            QUANTITY = items.QUANTITY,
        //            ITEM_PRICE = totalPrice
        //        }
        //    );
        //    StateHasChanged();
        //}


        //private async Task Decrease(RestaurantItemsViewModels items)
        //{
        //    if (items.QUANTITY <= 0)
        //        return;

        //    items.QUANTITY--;

        //    decimal totalPrice = items.QUANTITY * items.BASE_PRICE;
        //    await CartMasterViewServices.UPDATE_FD_CART_ITEMS(
        //        new CartItemsViewModels
        //        {
        //            USER_ID = User_Id,
        //            CART_ID = CART_ID,
        //            ITEM_ID = items.MENU_ITEM_ID,
        //            QUANTITY = items.QUANTITY,
        //            ITEM_PRICE = totalPrice
        //        }
        //    );

        //    StateHasChanged();
        //}

        public async Task RestaurantById(int RESTAURANT_ID)
        {
            var result = await RestaurantUserServices.Restaurant_ByID(RESTAURANT_ID);
            if (result != null)
            {
                RestaurantVm = result;
            }

            StateHasChanged();
        }


        private async Task Increase(RestaurantItemsViewModels item)
        {
            item.QUANTITY++;

            await CartMasterViewServices.UPDATE_FD_CART_ITEMS(
                new CartItemsViewModels
                {
                    USER_ID = User_Id,
                    CART_ID = CART_ID,
                    ITEM_ID = item.MENU_ITEM_ID,
                    QUANTITY = item.QUANTITY,
                    ITEM_PRICE = item.BASE_PRICE // ✅ UNIT PRICE
                }
            );
        }

        private async Task Decrease(RestaurantItemsViewModels item)
        {
            if (item.QUANTITY == 0)
                return;

            item.QUANTITY--;

            await CartMasterViewServices.UPDATE_FD_CART_ITEMS(
                new CartItemsViewModels
                {
                    USER_ID = User_Id,
                    CART_ID = CART_ID,
                    ITEM_ID = item.MENU_ITEM_ID,
                    QUANTITY = item.QUANTITY,
                    ITEM_PRICE = item.BASE_PRICE // ✅ UNIT PRICE
                }
            );
        }
        //public int CartCount => GridData.Sum(x => x.QUANTITY);
        public int CartCount => GridData.Count(x => x.QUANTITY > 0);

        public decimal CartAmount => GridData.Sum(x => x.QUANTITY * x.BASE_PRICE);


        //public int CartCount => GridData.Sum(x => x.QUANTITY);

        //public decimal CartAmount => GridData.Sum(x => x.QUANTITY * x.BASE_PRICE);


        public async Task CartClear()
        {

            var result = await CartMasterViewServices.ClearCart(CART_ID, User_Id);
            ReplaceItem.QUANTITY++;



            await AddUpdateCart();
            await LoadCartMaster();

            ReplaseCartDialog = false;
            StateHasChanged();
        }

        public async Task OpenItemDetails(int MENU_ITEM_ID)
        {
            await ItemById(MENU_ITEM_ID);
        }
        public async Task ItemById(int MENU_ITEM_ID)
        {
            var result = await RestaurantItemsServices.GET_RESTAURANT_ITEM_BYID(MENU_ITEM_ID);
            if (result != null)
            {
                RestaurantItemsVm = result;
            }

            StateHasChanged();
        }
        public void Back()
        {
            var Addres_Id = EncodeAndDecode.EncodeTo64(Convert.ToString(AddressId));
            var MessHomeId = EncodeAndDecode.EncodeTo64(Convert.ToString(RestTypeId));
            if (RestTypeId == 1)
            {
                NavigationManager.NavigateTo($"/FoodDashboard/{Addres_Id}");
            }
            if(RestTypeId==2 || RestTypeId==3)
            {
                NavigationManager.NavigateTo($"/MessServices/{MessHomeId}/{Addres_Id}");

            }
        }

        public async Task ToggleVeg(ChangeEventArgs e)
        {
            VegToggle = (bool)e.Value;

            if (VegToggle)
            {
                NonVegToggle = false;

                SelectedFoodTypeId = 1;
            }
            else
            {
                SelectedFoodTypeId = 0;
            }

            await RestaurantItemsList
            (
                Id,
                User_Id,
                SearchText ?? "0"
            );
        }

        public async Task ToggleNonVeg(ChangeEventArgs e)
        {
            NonVegToggle = (bool)e.Value;

            if (NonVegToggle)
            {
                VegToggle = false;

                SelectedFoodTypeId = 2;
            }
            else
            {
                SelectedFoodTypeId = 0;
            }

            await RestaurantItemsList
            (
                Id,
                User_Id,
                SearchText ?? "0"
            );
        }

    }
}