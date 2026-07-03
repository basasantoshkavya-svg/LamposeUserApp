using Blazored.LocalStorage;
using LAMPOSE.Services.CommonServices;
using LAMPOSE.Services.FoodServices;
using LAMPOSE.Services.StayInServices;
using LAMPOSE.Utilities;
using LAMPOSE.ViewModels.CommonViewModels;
using LAMPOSE.ViewModels.FoodViewModels;
using LAMPOSE.ViewModels.StayInViewModels;
using Lampose_Api.Components.Utilities;
using Microsoft.AspNetCore.Components;
using System;
using System.Data;

namespace LAMPOSE.Pages.Food_Module
{
    public partial class ViewCart
    {
        StayCouponsViewModels CouponsList = new StayCouponsViewModels();

        CartMasterViewModels CartVm = new CartMasterViewModels();
        CartItemsViewModels CartItemsVM = new CartItemsViewModels();
        OrderItemsViewModels Order = new OrderItemsViewModels();
        OrderMasterViewModels OrderMasterVM = new OrderMasterViewModels();
        RestaurantUserViewModels RestaurantVm = new RestaurantUserViewModels();
        //public List<CommonProcsViewModels> GridData = new List<CommonProcsViewModels>();
        public List<CartItemsViewModels> GridData = new List<CartItemsViewModels>();
        public List<ObjOrderItemsViewModels> OrderVm = new List<ObjOrderItemsViewModels>();
        public List<RestaurantItemsViewModels> RestItems = new List<RestaurantItemsViewModels>();
        [Inject] IStayCouponsServices StayCouponsServices { get; set; }
        public StayCouponsViewModels AppliedCoupon { get; set; }
        public decimal DiscountAmount { get; set; } = 0;
        [Inject] ICartMasterViewServices CartMasterViewServices { get; set; }
        [Inject] public NavigationManager NavigationManager { get; set; }
        [Inject] IRestaurantItemsServices RestaurantItemsServices { get; set; }
        [Inject] IOrderStatusServices OrderStatusServices { get; set; }
        [Inject] ILocalStorageService localStorage { get; set; }
        public UserAddressViewModel SelectedAddress = new();
        UserAddressViewModel AddressVm = new UserAddressViewModel();
        [Inject] IUserAddressServices UserAddressServices { get; set; }
        [Inject] IRestaurantUserServices RestaurantUserServices { get; set; }
      

        [Parameter] public string ParaId { get; set; }
        [Parameter] public string Rtypeid { get; set; }
        [Parameter] public string CouponId { get; set; }
        [Parameter] public string CartParaId { get; set; }
        public int Id { get; set; }
        public int RestTypeId { get; set; }
        public int OrderId { get; set; }
        public int User_Id { get; set; }
        public int COUPON_ID { get; set; }
        public int cpid { get; set; }
        int FLBack = 3;
        [Parameter] public string Addres_Id { get; set; }

        public int AddressId;
        public bool ShowLocationCanvas = false;
        protected override async Task OnInitializedAsync()
        {
            var token = await localStorage.GetItemAsync<string>("Lampose.Stay.Food.User_token");
            User_Id = JwtHelper.GetUserId(token);
            AddressId = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(Addres_Id));
            cpid = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(CartParaId));
            //if (AddressId == 0)
            //{
            //    ShowLocationCanvas = true;
            //}
            if (AddressId == 0)
            {
                ShowLocationCanvas = true;
                SelectedAddress = await localStorage.GetItemAsync<UserAddressViewModel>("SELECTED_ADDRESS");

            }
            if (AddressId > 0)
            {
                //await GetUserAddress_ById(AddressId);
                SelectedAddress = await UserAddressServices.GetUserAddress_ById(AddressId);

            }
            Id = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(ParaId));//restautentId = id
            RestTypeId = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(Rtypeid));
            if (!string.IsNullOrEmpty(CouponId))
            {
                COUPON_ID = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(CouponId));
            }
           
            await CartList(User_Id);
            await LoadSuggestionItems();
            await Restaurant_ByID(Id);
            if (COUPON_ID > 0)
            {
                await ApplyCoupon(COUPON_ID);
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
        public async Task CartList(int User_Id)
        {
            GridData = new List<CartItemsViewModels>();

            var result = await CartMasterViewServices.GetCartDetails(User_Id);

            if (result != null)
            {
                foreach (var item in result)
                {
                    GridData.Add(new CartItemsViewModels()
                    {
                        CART_ITEM_ID = item.CART_ITEM_ID,
                        CART_ID = item.CART_ID,
                        ITEM_ID = item.ITEM_ID,
                        VARIANT_ID = item.VARIANT_ID,
                        QUANTITY = item.QUANTITY,
                        ITEM_PRICE = item.ITEM_PRICE,
                        ITEM_TOTAL = item.ITEM_TOTAL,
                        ITEM_NAME = item.ITEM_NAME


                        // ✅ map remaining properties if any
                    });
                }
            }

            StateHasChanged();
        }
        //       public async Task RestaurantItemsList
        //(
        //    int RESTAURANT_ID,
        //    int USER_ID
        //)
        //       {
        //           RestItems = new List<RestaurantItemsViewModels>();

        //           var result =
        //           await RestaurantItemsServices
        //           .GETLIST_RESTAURANT_MENU_ITEM
        //           (
        //               RESTAURANT_ID,
        //               USER_ID,
        //               "0",
        //               SelectedFoodTypeId
        //           );

        //           if (result != null)
        //           {
        //               RestItems = result.ToList();
        //           }

        //           StateHasChanged();
        //       }


        public async Task LoadSuggestionItems()
        {
            RestItems = new List<RestaurantItemsViewModels>();

            var result =
            await RestaurantItemsServices
            .GET_SUGGESTION_ITEMS
            (
                Id,
                User_Id,
                SelectedFoodTypeId
            );

            if (result != null)
            {
                RestItems = result.ToList();
            }

            StateHasChanged();
        }

        RestaurantItemsViewModels ReplaceItem =
        new RestaurantItemsViewModels();

        public async Task AddSuggestionItem
        (
            RestaurantItemsViewModels item
        )
        {
            ReplaceItem = item;

            item.QUANTITY++;

            await CartMasterViewServices.AddUpdateCart
            (
                new CartMasterViewModels
                {
                    USER_ID = User_Id,
                    RESTAURANT_ID = item.RESTAURANT_ID
                },

                new List<objCartItemsViewModels>
                {
            new objCartItemsViewModels
            {
                ITEM_ID = item.MENU_ITEM_ID,
                VARIANT_ID = 0,
                QUANTITY = item.QUANTITY,

                ITEM_PRICE =
                item.DISCOUNT_PRICE > 0
                ? item.DISCOUNT_PRICE
                : item.BASE_PRICE
            }
                }
            );

            // REFRESH CART
            await CartList(User_Id);

            // REFRESH SUGGESTIONS
            await LoadSuggestionItems();

            StateHasChanged();
        }
        public int SelectedFoodTypeId = 0;
        public async Task VegFilter()
        {
            if (SelectedFoodTypeId == 1)
            {
                SelectedFoodTypeId = 0;
            }
            else
            {
                SelectedFoodTypeId = 1;
            }

            await RestaurantItemsList(Id, User_Id);

            await LoadSuggestionItems();
        }

        public async Task NonVegFilter()
        {
            if (SelectedFoodTypeId == 2)
            {
                SelectedFoodTypeId = 0;
            }
            else
            {
                SelectedFoodTypeId = 2;
            }

            await RestaurantItemsList(Id, User_Id);

            await LoadSuggestionItems();
        }

        public async Task RestaurantItemsList
(
    int RESTAURANT_ID,
    int USER_ID
)
        {
            RestItems = new List<RestaurantItemsViewModels>();

            var result =
            await RestaurantItemsServices
            .GETLIST_RESTAURANT_MENU_ITEM
            (
                RESTAURANT_ID,
                USER_ID,
                "0",
                SelectedFoodTypeId
            );

            if (result != null)
            {
                RestItems = result.ToList();
            }

            StateHasChanged();
        }

        //public async Task RestaurantItemsList(int RESTAURANT_ID, int USER_ID)
        //{
        //    RestItems = new List<RestaurantItemsViewModels>();
        //    var result = await RestaurantItemsServices.GETLIST_RESTAURANT_MENU_ITEM(RESTAURANT_ID, USER_ID);
        //    if (result != null)
        //    {
        //        foreach (var item in result)
        //        {

        //            RestItems.Add(new RestaurantItemsViewModels()
        //            {

        //                MENU_ITEM_ID = item.MENU_ITEM_ID,
        //                RESTAURANT_ID = item.RESTAURANT_ID,
        //                ITEM_NAME = item.ITEM_NAME,
        //                ITEM_DESCRIPTION = item.ITEM_DESCRIPTION,
        //                CATEGORY_ID = item.CATEGORY_ID,
        //                FOOD_TYPE_ID = item.FOOD_TYPE_ID,
        //                BASE_PRICE = item.BASE_PRICE,
        //                DISCOUNT_PRICE = item.DISCOUNT_PRICE,
        //                DISCOUNT_PERCENT = item.DISCOUNT_PERCENT,
        //                PREP_TIME_MINUTES = item.PREP_TIME_MINUTES,
        //                IS_AVAILABLE = item.IS_AVAILABLE,
        //                IS_BESTSELLER = item.IS_BESTSELLER,
        //                IS_RECOMMENDED = item.IS_RECOMMENDED,
        //                AVERAGE_RATING = item.AVERAGE_RATING,
        //                TOTAL_REVIEWS = item.TOTAL_REVIEWS,
        //                ITEM_IMAGE = item.ITEM_IMAGE,
        //                DISPLAY_ORDER = item.DISPLAY_ORDER,
        //                ACTIVE = item.ACTIVE,
        //                STATUS = item.STATUS,
        //                CREATED_DATE = item.CREATED_DATE,
        //                UPDATED_DATE = item.UPDATED_DATE,
        //                CREATED_BY = item.CREATED_BY,
        //                UPDATED_BY = item.UPDATED_BY,
        //                SellingPrice = item.SellingPrice,
        //                SpiceLevel = item.SpiceLevel,
        //                ServesCount = item.ServesCount,
        //                PreparationTimeMin = item.PreparationTimeMin,
        //                CalorieCount = item.CalorieCount,
        //                AverageRating = item.AverageRating,
        //                TotalRatings = item.TotalRatings,
        //                TotalOrders = item.TotalOrders,
        //                SortOrder = item.SortOrder,
        //                TAG_ID = item.TAG_ID,
        //                CUISINE_ID = item.CUISINE_ID,
        //            });
        //        }

        //    }
        //    StateHasChanged();
        //}


        //public void Back()
        //{
        //    var ParaId = EncodeAndDecode.EncodeTo64(Convert.ToString(Id));
        //    var Addres_Id = EncodeAndDecode.EncodeTo64(Convert.ToString(AddressId));
        //    var Rtypeid = EncodeAndDecode.EncodeTo64(Convert.ToString(RestTypeId));

        //    NavigationManager.NavigateTo($"/SelectedHotel/{ParaId}/{Addres_Id}/{Rtypeid}");
        //}
        public async Task Back()
        {

            if (cpid == 1)
            {
                var Address_Id = EncodeAndDecode.EncodeTo64(Convert.ToString(AddressId));
                NavigationManager.NavigateTo($"FoodDashboard/{Address_Id}");
            }
            else if (cpid == 2)
            {
                var ParaId = EncodeAndDecode.EncodeTo64(Convert.ToString(Id));
                var Addres_Id = EncodeAndDecode.EncodeTo64(Convert.ToString(AddressId));
                var Rtypeid = EncodeAndDecode.EncodeTo64(Convert.ToString(RestTypeId));
                NavigationManager.NavigateTo($"/SelectedHotel/{ParaId}/{Addres_Id}/{Rtypeid}");
            }
        }
        public void GoToAddress()
        {
            var BparaId = EncodeAndDecode.EncodeTo64(FLBack.ToString());
            var RestId = EncodeAndDecode.EncodeTo64(Convert.ToString(Id));
            var Addres_Id = EncodeAndDecode.EncodeTo64(Convert.ToString(AddressId));
            var Rtypeid = EncodeAndDecode.EncodeTo64(Convert.ToString(RestTypeId));
            var CouponId = EncodeAndDecode.EncodeTo64(Convert.ToString(COUPON_ID));
            var CartParaId = EncodeAndDecode.EncodeTo64(Convert.ToString(cpid));
            NavigationManager.NavigateTo($"/Locations/{BparaId}/{RestId}/{CouponId}/{Addres_Id}/{Rtypeid}/{CartParaId}");
        }

        public async Task GotoVouchers()
        {
            var RestaurantId = EncodeAndDecode.EncodeTo64(Convert.ToString(Id));
            var Rtypeid = EncodeAndDecode.EncodeTo64(Convert.ToString(RestTypeId));
            var Addres_Id = EncodeAndDecode.EncodeTo64(Convert.ToString(AddressId));
            var CartParaId = EncodeAndDecode.EncodeTo64(Convert.ToString(cpid));
            var BackPara = EncodeAndDecode.EncodeTo64("1");
            var BookingId = EncodeAndDecode.EncodeTo64("0");


            //var RestId = EncodeAndDecode.EncodeTo64(Convert.ToString(Id));
            NavigationManager.NavigateTo($"/Voucher_Offers/{RestaurantId}/{Addres_Id}/{Rtypeid}/{CartParaId}/{BackPara}/{BookingId}");

        }

    


        //private async Task Increase(CartItemsViewModels items)
        //{
        //    items.QUANTITY++;

        //    // UI total (calculated only)
        //    //items.ITEM_TOTAL = items.QUANTITY * items.ITEM_PRICE;
        //    //decimal Item_Total_Price = items.QUANTITY / items.ITEM_PRICE;
        //    //items.ITEM_TOTAL = items.QUANTITY * Item_Total_Price;

        //    await CartMasterViewServices.UPDATE_FD_CART_ITEMS(
        //        new CartItemsViewModels
        //        {
        //            USER_ID = User_Id,
        //            CART_ID = items.CART_ID,
        //            ITEM_ID = items.ITEM_ID,
        //            QUANTITY = items.QUANTITY,

        //            // ✅ ALWAYS send UNIT PRICE
        //            ITEM_PRICE = items.ITEM_PRICE
        //        }
        //    );

        //    StateHasChanged();
        //}

        //private async Task Decrease(CartItemsViewModels items)
        //{
        //    if (items.QUANTITY <= 0)
        //        return;

        //    items.QUANTITY--;

        //    items.ITEM_TOTAL = items.QUANTITY * items.ITEM_PRICE;

        //    await CartMasterViewServices.UPDATE_FD_CART_ITEMS(
        //        new CartItemsViewModels
        //        {
        //            USER_ID = User_Id,
        //            CART_ID = items.CART_ID,
        //            ITEM_ID = items.ITEM_ID,
        //            QUANTITY = items.QUANTITY,

        //            // ✅ ALWAYS send UNIT PRICE
        //            ITEM_PRICE = items.ITEM_PRICE
        //        }
        //    );

        //    if (items.QUANTITY == 0)
        //        GridData.Remove(items);

        //    StateHasChanged();
        //}




        private async Task Increase(CartItemsViewModels item)
        {
            item.QUANTITY++;

            await CartMasterViewServices.UPDATE_FD_CART_ITEMS(
                new CartItemsViewModels
                {
                    USER_ID = User_Id,
                    CART_ID = item.CART_ID,
                    ITEM_ID = item.ITEM_ID,
                    QUANTITY = item.QUANTITY,
                    ITEM_PRICE = item.ITEM_PRICE // ✅ UNIT PRICE
                }
            );

            await CartList(User_Id); // 🔥 refresh from DB
        }



        //private async Task Decrease(CartItemsViewModels item)
        //{
        //    if (item.QUANTITY == 0)
        //    {
        //        await LoadSuggestionItems();
        //        return;
        //    }


        //    item.QUANTITY--;

        //    await CartMasterViewServices.UPDATE_FD_CART_ITEMS(
        //        new CartItemsViewModels
        //        {
        //            USER_ID = User_Id,
        //            CART_ID = item.CART_ID,
        //            ITEM_ID = item.ITEM_ID,
        //            QUANTITY = item.QUANTITY,
        //            ITEM_PRICE = item.ITEM_PRICE // ✅ UNIT PRICE
        //        }
        //    );

        //    await CartList(User_Id); // 🔥 refresh from DB

        //}

        private async Task Decrease(CartItemsViewModels item)
        {
            if (item.QUANTITY <= 0)
                return;

            item.QUANTITY--;

            await CartMasterViewServices.UPDATE_FD_CART_ITEMS(
                new CartItemsViewModels
                {
                    USER_ID = User_Id,
                    CART_ID = item.CART_ID,
                    ITEM_ID = item.ITEM_ID,
                    QUANTITY = item.QUANTITY,
                    ITEM_PRICE = item.ITEM_PRICE
                }
            );

            // REFRESH CART ONLY
            await CartList(User_Id);

            // ONLY WHEN ITEM REMOVED COMPLETELY
            if (item.QUANTITY == 0)
            {
                await LoadSuggestionItems();
            }

            StateHasChanged();
        }

        #region SaveOrder
        //public async Task HandleSumbit()
        //{
        //    OrderMasterVM.USER_ID = User_Id;
        //    OrderMasterVM.RESTAURANT_ID = Id;
        //    OrderMasterVM.ITEM_TOTAL = CartTotal;

        //    List<ObjOrderItemsViewModels> OrderVm = new List<ObjOrderItemsViewModels>
        //    {
        //        new ObjOrderItemsViewModels
        //      {

        //               ORDER_ITEM_ID = Order.ORDER_ITEM_ID,
        //               ORDER_ID = Order.ORDER_ID,
        //               MENU_ITEM_ID = Order.MENU_ITEM_ID,
        //               ITEM_NAME = Order.ITEM_NAME,
        //               QUANTITY = Order.QUANTITY,
        //               ITEM_PRICE = Order.ITEM_PRICE,
        //               TOTAL_PRICE = Order.TOTAL_PRICE,
        //               SPECIAL_INSTRUCTIONS = Order.SPECIAL_INSTRUCTIONS,

        //        }
        //    };
        //    var result = await OrderStatusServices.PlaceOrder(OrderMasterVM, OrderVm);
        //    StateHasChanged();
        //}


        public string ReferenceType = "ORDERS";
        public async Task HandleSumbit()
        {
            try
            {
                OrderMasterVM.USER_ID = User_Id;
                OrderMasterVM.RESTAURANT_ID = Id;
                OrderMasterVM.ITEM_TOTAL = CartTotal;
                OrderMasterVM.DISCOUNT_AMOUNT = DiscountAmount;
                OrderMasterVM.TOTAL_AMOUNT = PayableAmount;
                OrderMasterVM.GrandTotal = PayableAmount;
                OrderMasterVM.OItemsCount = GridData.Count(x => x.QUANTITY > 0);
                OrderMasterVM.COUPON_ID = COUPON_ID > 0 ? COUPON_ID : 0;
                OrderMasterVM.ADDRESS_ID = AddressId;

                List<ObjOrderItemsViewModels> orderItemsList =
                    new List<ObjOrderItemsViewModels>();

                foreach (var item in GridData)
                {
                    orderItemsList.Add(new ObjOrderItemsViewModels
                    {
                        ORDER_ITEM_ID = Order.ORDER_ITEM_ID,
                        ORDER_ID = Order.ORDER_ID,

                        MENU_ITEM_ID = item.ITEM_ID,

                        ITEM_NAME = item.ITEM_NAME,
                        QUANTITY = item.QUANTITY,
                        ITEM_PRICE = item.ITEM_PRICE,
                        TOTAL_PRICE = item.QUANTITY * item.ITEM_PRICE,
                        SPECIAL_INSTRUCTIONS = ""
                    });
                }

                // 4️⃣ Call Service
                var result = await OrderStatusServices.PlaceOrder(OrderMasterVM, orderItemsList);
                var OrderId = EncodeAndDecode.EncodeTo64(result.ToString());
                var RefType = EncodeAndDecode.EncodeTo64(ReferenceType);
                var RestaurentId = EncodeAndDecode.EncodeTo64(Convert.ToString(Id));//id = restaurent id
                var CouponId = EncodeAndDecode.EncodeTo64(Convert.ToString(COUPON_ID));
                var RestaureTyId = EncodeAndDecode.EncodeTo64(Convert.ToString(RestTypeId));
                var CartParaId = EncodeAndDecode.EncodeTo64(Convert.ToString(cpid));
                var Address_Id = EncodeAndDecode.EncodeTo64(Convert.ToString(AddressId));
                //NavigationManager.NavigateTo($"/PaymentOptions/{OrderId}/{RefType}");
                NavigationManager.NavigateTo($"/PaymentOptions/{OrderId}/{RefType}/{RestaurentId}/{CouponId}/{RestaureTyId}/{CartParaId}/{Address_Id}");
                StateHasChanged();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        #endregion

        public decimal CartTotal => GridData.Sum(x => x.ITEM_TOTAL);
        //public int CartCount => GridData.Sum(x => x.QUANTITY);
        public int CartCount => GridData.Count(x => x.QUANTITY > 0);



        //public decimal CartTotal => GridData.Sum(x => x.ITEM_TOTAL);

        //public int CartCount => GridData?.Count() ?? 0;

        public decimal PayableAmount => Math.Max(0, CartTotal - DiscountAmount + OrderMasterVM.DELIVERY_CHARGES + OrderMasterVM.TAX_AMOUNT);

        public async Task ApplyCoupon(int couponId)
        {
            var coupon = await StayCouponsServices.ST_COUPONS_BY_ID(couponId);

            if (coupon == null)
                return;

            AppliedCoupon = coupon;

            decimal itemTotal = CartTotal;

            if (coupon.DISCOUNT_TYPE == "PERCENT")
            {
                DiscountAmount = itemTotal * coupon.DISCOUNT_VALUE / 100;
            }
            else
            {
                DiscountAmount = coupon.DISCOUNT_VALUE;
            }

            DiscountAmount = Math.Min(DiscountAmount, itemTotal);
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

        public async Task RemoveCoupon()
        {
            COUPON_ID = 0;
            DiscountAmount = 0;
            StateHasChanged();

        }
    }
}
