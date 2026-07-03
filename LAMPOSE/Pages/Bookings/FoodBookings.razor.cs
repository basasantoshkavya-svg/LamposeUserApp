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
using System;

namespace LAMPOSE.Pages.Bookings
{
    public partial class FoodBookings
    {
        public List<OrderMasterViewModels> GridData = new List<OrderMasterViewModels>();
        public List<OrderItemsViewModels> OrderItmLst = new List<OrderItemsViewModels>();
        public List<DINE_SLOT_BOOKING> Slotlist = new List<DINE_SLOT_BOOKING>();
        FoodRatingsViewModels RatingVm = new FoodRatingsViewModels();
        RestaurantUserViewModels RestaurantVm = new RestaurantUserViewModels();
        [Inject] IDineinServices DineinServices { get; set; }
        [Inject] IOrderStatusServices OrderStatusServices { get; set; }
        [Inject] IFoodRatingsServices FoodRatingsServices { get; set; }
        [Inject] ILocalStorageService localStorage { get; set; }
        [Inject] public NavigationManager NavigationManager { get; set; }
        [Inject] public IRestaurantUserServices RestaurantUserServices { get; set; }
        [Parameter] public string ParaId { get; set; }
        [Parameter] public string Address_Id { get; set; }
        [Parameter] public string BparaId { get; set; }


        public int RESTAURANT_ID { get; set; }
        public int AddressId { get; set; }
        public int User_Id { get; set; }
        public DateTime BOOKING_DATE { get; set; }
        public int REVIEW_ID { get; set; }
        public int BackPara { get; set; }
        public Dictionary<int, int> SelectedFoodRatings
             = new Dictionary<int, int>();

        public Dictionary<int, int> SelectedDeliveryRatings
                    = new Dictionary<int, int>();
        private Dictionary<int, bool> IsFoodRatingSubmitted = new();

        private Dictionary<int, bool> IsDeliveryRatingSubmitted = new();


        protected override async Task OnInitializedAsync()
        {
            var token = await localStorage.GetItemAsync<string>("Lampose.Stay.Food.User_token");
            User_Id = JwtHelper.GetUserId(token);
            BackPara = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(BparaId));
            AddressId = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(Address_Id));

            await OrderList(User_Id);
            await DineSlotList(User_Id, RESTAURANT_ID, BOOKING_DATE);

        }
        public async Task OrderList(int USER_ID)
        {

            GridData = new List<OrderMasterViewModels>();
            var result = await OrderStatusServices.GetListOfOrderMaster(USER_ID);
            if (result != null)
            {
                foreach (var item in result)
                {

                    GridData.Add(new OrderMasterViewModels()
                    {
                        ORDER_ID = item.ORDER_ID,
                        ORDER_CODE = item.ORDER_CODE,
                        USER_ID = item.USER_ID,
                        RESTAURANT_ID = item.RESTAURANT_ID,
                        ORDER_TYPE = item.ORDER_TYPE,
                        ORDER_DATE = item.ORDER_DATE,
                        ITEM_TOTAL = item.ITEM_TOTAL,
                        TOTAL_AMOUNT = item.TOTAL_AMOUNT,
                        ORDER_STATUS = item.ORDER_STATUS,
                        RESTAURANT_Name = item.RESTAURANT_Name,
                        OItemsCount = item.OItemsCount,

                    });
                    await Task.WhenAll( LoadRatingsByOrderId(item.ORDER_ID), Restaurant_ByID(item.RESTAURANT_ID));
                }

            }
            StateHasChanged();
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

        public async Task DineSlotList(int USER_ID, int RESTAURANT_ID, DateTime BOOKING_DATE)
        {
            Slotlist = new List<DINE_SLOT_BOOKING>();

            var result = await DineinServices.GetListDine_Bookings(USER_ID, 0, BOOKING_DATE.ToString("yyyy-MM-dd"));

            if (result != null)
            {
                foreach (var item in result)
                {
                    Slotlist.Add(new DINE_SLOT_BOOKING
                    {
                        BOOKING_ID = item.BOOKING_ID,
                        RESTAURANT_ID = item.RESTAURANT_ID,
                        SLOT_ID = item.SLOT_ID,
                        USER_ID = item.USER_ID,
                        NO_OF_GUESTS = item.NO_OF_GUESTS,
                        BOOKING_DATE = item.BOOKING_DATE,
                        BOOKING_STATUS = item.BOOKING_STATUS,
                        RESTAURANT_NAME = item.RESTAURANT_NAME,

                    });
                }
            }

            StateHasChanged();
        }


     


        private async Task FoodRatings(OrderMasterViewModels item,  string ratingType, int rating)
        {
          
            try
            {
                var Rating = new FoodRatingsViewModels
                {
                    REVIEW_ID = 0,

                    ORDER_ID = item.ORDER_ID,

                    USER_ID = User_Id,

                    RESTAURANT_ID = item.RESTAURANT_ID,

                    FOOD_RATING = ratingType == "FOOD"
                    ? rating
                    : SelectedFoodRatings.ContainsKey(item.ORDER_ID)
                        ? SelectedFoodRatings[item.ORDER_ID]
                        : 0,

                    DELIVERY_RATING = ratingType == "DELIVERY"
                    ? rating
                    : SelectedDeliveryRatings.ContainsKey(item.ORDER_ID)
                        ? SelectedDeliveryRatings[item.ORDER_ID]
                        : 0,

                    OVERALL_RATING = rating,

                    REVIEW_TEXT = "",

                    REVIEW_DATE = DateTime.Now,

                    RESTAURANT_RESPONSE = "",

                    RESPONSE_DATE = DateTime.Now,

                    RESTAURANT_TYPE_ID = 0
                };

                var result =
                    await FoodRatingsServices
                    .ADDUPDATE_FD_REVIEWS(Rating);
               
                if (result)
                {
                    await LoadRatingsByOrderId(item.ORDER_ID);
                }
                
            }
            
            catch (Exception ex)
            {

            }
        }


        public async Task LoadRatingsByOrderId(int ORDER_ID)
        {
            var result =
                await FoodRatingsServices
                .GET_REVIEW_BY_Order_ID(ORDER_ID);

            if (result != null)
            {
                // FOOD RATING
                if (SelectedFoodRatings.ContainsKey(ORDER_ID))
                {
                    SelectedFoodRatings[ORDER_ID]
                        = Convert.ToInt32(result.FOOD_RATING);
                }
                else
                {
                    SelectedFoodRatings.Add(
                        ORDER_ID,
                        Convert.ToInt32(result.FOOD_RATING));
                }

                // DELIVERY RATING
                if (SelectedDeliveryRatings.ContainsKey(ORDER_ID))
                {
                    SelectedDeliveryRatings[ORDER_ID]
                        = Convert.ToInt32(result.DELIVERY_RATING);
                }
                else
                {
                    SelectedDeliveryRatings.Add(
                        ORDER_ID,
                        Convert.ToInt32(result.DELIVERY_RATING));
                }

                // FOOD DISABLE
                if (Convert.ToInt32(result.FOOD_RATING) > 0)
                {
                    if (IsFoodRatingSubmitted.ContainsKey(ORDER_ID))
                    {
                        IsFoodRatingSubmitted[ORDER_ID] = true;
                    }
                    else
                    {
                        IsFoodRatingSubmitted.Add(ORDER_ID, true);
                    }
                }

                // DELIVERY DISABLE
                if (Convert.ToInt32(result.DELIVERY_RATING) > 0)
                {
                    if (IsDeliveryRatingSubmitted.ContainsKey(ORDER_ID))
                    {
                        IsDeliveryRatingSubmitted[ORDER_ID] = true;
                    }
                    else
                    {
                        IsDeliveryRatingSubmitted.Add(ORDER_ID, true);
                    }
                }
            }

            StateHasChanged();
        }

        private async Task DinePay(int DineinId)
        {
            {
                var ParaId = EncodeAndDecode.EncodeTo64(Convert.ToString(DineinId));
                var BparaId = EncodeAndDecode.EncodeTo64(Convert.ToString(2));
                var Address_Id = EncodeAndDecode.EncodeTo64(Convert.ToString(AddressId));

                NavigationManager.NavigateTo($"/DineInPayment/{ParaId}/{BparaId}/{Address_Id}");
            }
        }

        public void Back()
        {

            if (BackPara == 1)
            {
                var Address_Id = EncodeAndDecode.EncodeTo64(Convert.ToString(AddressId));

                NavigationManager.NavigateTo($"/FoodDashboard/{Address_Id}");
            }
            else if (BackPara == 2)
            {
                //NavigationManager.NavigateTo($"/FoodDashboard/" +
                //    $"");
                var Address_Id = EncodeAndDecode.EncodeTo64(Convert.ToString(AddressId));

                NavigationManager.NavigateTo($"/Profile/{Address_Id}");
            }
        }

        public async Task OrderItemList(int ORDER_ID)
        {
            var result = await OrderStatusServices.GETLIST_ORDER_ITEMS(ORDER_ID);

            if (result != null)
            {
                OrderItmLst = result.ToList();
            }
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
    }
}
