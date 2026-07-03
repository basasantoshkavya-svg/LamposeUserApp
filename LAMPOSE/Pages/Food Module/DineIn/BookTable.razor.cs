using Blazored.LocalStorage;
using Blazored.Toast.Services;
using LAMPOSE.Services.FoodServices;
using LAMPOSE.Utilities;
using LAMPOSE.ViewModels.FoodViewModels;
using Microsoft.AspNetCore.Components;
using System;
using System.ComponentModel.Design.Serialization;
using System.Linq;

namespace LAMPOSE.Pages.Food_Module.DineIn
{
    public partial class BookTable
    {
        RestaurantUserViewModels RestaurantVm = new RestaurantUserViewModels();
        DINE_SLOT_BOOKING DineinbookingVm = new DINE_SLOT_BOOKING();
        public List<DineinViewModels> Slotlist = new List<DineinViewModels>();

        [Inject] IDineinServices DineinServices { get; set; }
        [Inject] ILocalStorageService localStorage { get; set; }
        [Inject] IRestaurantUserServices RestaurantUserServices { get; set; }
        [Parameter] public string ParaId { get; set; }
        public int RESTAURANT_ID { get; set; }
        public int USER_ID { get; set; }
        protected override async Task OnInitializedAsync()
        {
            var token = await localStorage.GetItemAsync<string>("Lampose.Stay.Food.User_token");
            USER_ID = JwtHelper.GetUserId(token);
            RESTAURANT_ID = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(ParaId));
            await DineSlotList(RESTAURANT_ID);
            await Restaurant_ByID(RESTAURANT_ID);


        }



        //Increase Decrease 
        private int GuestCount = 0;

        private void Increase()
        {
            GuestCount++;
        }

        private void Decrease()
        {
            if (GuestCount > 0)
            {
                GuestCount--;
            }
        }


        //Dates Load (1week)


        private List<DateTime> DateList = new();
        private DateTime SelectedDate = DateTime.Today;

        protected override void OnInitialized()
        {
            // Today + next 5 days (total 6 days)
            for (int i = 0; i <= 5; i++)
            {
                DateList.Add(DateTime.Today.AddDays(i));
            }
        }

        private void SelectDate(DateTime date)
        {
            SelectedDate = date;
        }

        private string GetDayLabel(DateTime date)
        {
            if (date.Date == DateTime.Today)
                return "Today";
            if (date.Date == DateTime.Today.AddDays(1))
                return "Tomorrow";

            return date.ToString("dddd"); // Monday, Tuesday, etc.
        }


        //Load the slots

        public async Task DineSlotList(int RESTAURANT_ID)
        {
            Slotlist = new List<DineinViewModels>();

            var result = await DineinServices.GetDineSlotsByRestaurant(RESTAURANT_ID);

            if (result != null)
            {
                foreach (var item in result)
                {
                    Slotlist.Add(new DineinViewModels
                    {
                        SLOT_ID = item.SLOT_ID,
                        RESTAURANT_ID = item.RESTAURANT_ID,
                        SLOT_NAME = item.SLOT_NAME,
                        START_TIME = item.START_TIME,
                        END_TIME = item.END_TIME,
                        MAX_CAPACITY = item.MAX_CAPACITY
                    });
                }
            }

            StateHasChanged();
        }
        private int? SelectedMealId = 10;   // default Lunch
        private int? SelectedSlotId = null;
        private TimeSpan SelectedSlotTime { get; set; }

        // Filter slots based on selected meal
        private List<DineinViewModels> FilteredSlots =>
            Slotlist.Where(s => s.SLOT_NAME == SelectedMealId).ToList();

        // Meal click
        private void SelectMeal(int mealId)
        {
            SelectedMealId = mealId;
            SelectedSlotId = null;
        }

        // Slot click
        private void SelectSlot(DineinViewModels slot)
        {
            SelectedSlotId = slot.SLOT_ID;
            SelectedSlotTime = slot.START_TIME;
        }

        // Time formatting
        private string FormatTime(TimeSpan time)
        {
            return DateTime.Today.Add(time).ToString("h:mm tt");
        }



        #region By_Id
        public async Task Restaurant_ByID(int RESTAURANT_ID)
        {

            var result = await RestaurantUserServices.Restaurant_ByID(RESTAURANT_ID);
            if (result != null)
            {
                RestaurantVm = result;
                //RestaurantVm.RESTAURANT_ID = result.RESTAURANT_ID;
                //RestaurantVm.USER_ID = result.USER_ID;
                //RestaurantVm.GROUP_ID = result.GROUP_ID;
                //RestaurantVm.RESTAURANT_CODE = result.RESTAURANT_CODE;
                //RestaurantVm.RESTAURANT_NAME = result.RESTAURANT_NAME;
                //RestaurantVm.RESTAURANT_TYPE_ID = result.RESTAURANT_TYPE_ID;
                //RestaurantVm.CONTACT_PERSON = result.CONTACT_PERSON;
                //RestaurantVm.GST_NUMBER = result.GST_NUMBER;
                //RestaurantVm.FSSAI_LICENSE = result.FSSAI_LICENSE;
                //RestaurantVm.OPENING_TIME = result.OPENING_TIME;
                //RestaurantVm.CLOSING_TIME = result.CLOSING_TIME;
                //RestaurantVm.IS_OPEN = result.IS_OPEN;
                //RestaurantVm.IS_VERIFIED = result.IS_VERIFIED;
                //RestaurantVm.VERIFIED_DATE = result.VERIFIED_DATE;
                //RestaurantVm.VERIFIED_BY = result.VERIFIED_BY;
                //RestaurantVm.AVERAGE_RATING = result.AVERAGE_RATING;
                //RestaurantVm.TOTAL_REVIEWS = result.TOTAL_REVIEWS;
                //RestaurantVm.TOTAL_ORDERS = result.TOTAL_ORDERS;
                //RestaurantVm.MIN_PRICE = result.MIN_PRICE;
                //RestaurantVm.MAX_PRICE = result.MAX_PRICE;
                //RestaurantVm.DELIVERY_RADIUS_KM = result.DELIVERY_RADIUS_KM;
                //RestaurantVm.MIN_ORDER_VALUE = result.MIN_ORDER_VALUE;
                //RestaurantVm.SUPPORTS_SUBSCRIPTION = result.SUPPORTS_SUBSCRIPTION;
                //RestaurantVm.SUPPORTS_DINE_IN = result.SUPPORTS_DINE_IN;
                //RestaurantVm.PAN = result.PAN;
                //RestaurantVm.ZoneId = result.ZoneId;
                //RestaurantVm.PhoneNumber = result.PhoneNumber;
                //RestaurantVm.Email = result.Email;
                //RestaurantVm.AddressLine1 = result.AddressLine1;
                //RestaurantVm.AddressLine2 = result.AddressLine2;
                //RestaurantVm.City = result.City;
                //RestaurantVm.State = result.State;
                //RestaurantVm.PinCode = result.PinCode;
                //RestaurantVm.Latitude = result.Latitude;
                //RestaurantVm.Longitude = result.Longitude;
                //RestaurantVm.PackagingCharges = result.PackagingCharges;
                //RestaurantVm.TotalRatings = result.TotalRatings;
                //RestaurantVm.WhatsApp_Number = result.WhatsApp_Number;
                //RestaurantVm.CUISINE_ID = result.CUISINE_ID;
                //RestaurantVm.IS_SUBMIT = result.IS_SUBMIT;
            }

            StateHasChanged();
        }

        #endregion



        #region save

        public async Task HandleSumbit()
        {
            if (GuestCount <= 0)
            {
                // You can show toast: "Please select guests"
                return;
            }

            if (SelectedSlotId == null)
            {
                // Show message: "Please select slot"
                return;
            }
            var roleform = new DINE_SLOT_BOOKING()
            {

                BOOKING_ID = DineinbookingVm.BOOKING_ID,
                RESTAURANT_ID = RESTAURANT_ID,
                //RESTAURANT_NAME = DineinbookingVm.RESTAURANT_NAME ?? "",
                SLOT_ID = SelectedSlotId.Value,
                USER_ID = USER_ID,
                NO_OF_GUESTS = GuestCount,
                BOOKING_DATE = SelectedDate.AddDays(1),
                BOOKING_STATUS = 1,
            };
            //Console.WriteLine($"SelectedDate = {SelectedDate}");
            //Console.WriteLine($"Date Sent = {roleform.BOOKING_DATE}");

            var result = await DineinServices.AddUpdate_DineBooking(roleform);
           var DineIn = EncodeAndDecode.EncodeTo64(result.ToString());

            Navigation.NavigateTo($"/BookingConfirmed/{DineIn}");

            //if (brandMasterViewModel.BrandId == 0)
            //{
            //    ToastService.ShowSuccess("Details Saved successfully");
            //}
            //else
            //{
            //    ToastService.ShowSuccess("Details updated successfully");
            //}
            //await brandLists();
            StateHasChanged();
        }

        #endregion save



    }



}
