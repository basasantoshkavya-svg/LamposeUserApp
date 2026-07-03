using Blazored.LocalStorage;
using LAMPOSE.Services.FoodServices;
using LAMPOSE.Utilities;
using LAMPOSE.ViewModels.FoodViewModels;
using Microsoft.AspNetCore.Components;

namespace LAMPOSE.Pages.Food_Module.DineIn
{
    public partial class BookingConfirmed
    {
        public List<DINE_SLOT_BOOKING> Slotlist = new List<DINE_SLOT_BOOKING>();
        DINE_SLOT_BOOKING DineInVm = new DINE_SLOT_BOOKING();

        [Inject] IDineinServices DineinServices { get; set; }
        [Inject] ILocalStorageService localStorage { get; set; }
        [Parameter] public string DineIn { get; set; }
        public int DineIn_Id { get; set; }
        public int USER_ID { get; set; }
        protected override async Task OnInitializedAsync()
        {
            var token = await localStorage.GetItemAsync<string>("Lampose.Stay.Food.User_token");
            USER_ID = JwtHelper.GetUserId(token);

            DineIn_Id = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(DineIn));
            await DineinBookingById(DineIn_Id);


        }


        //public async Task DineSlotList(int USER_ID, int RESTAURANT_ID)
        //{
        //    Slotlist = new List<DINE_SLOT_BOOKING>();

        //    var result = await DineinServices.GetListDine_Bookings(USER_ID, 0, null);

        //    if (result != null)
        //    {
        //        foreach (var item in result)
        //        {
        //            Slotlist.Add(new DINE_SLOT_BOOKING
        //            {
        //                BOOKING_ID = item.BOOKING_ID,
        //                RESTAURANT_ID = item.RESTAURANT_ID,
        //                SLOT_ID = item.SLOT_ID,
        //                USER_ID = item.USER_ID,
        //                NO_OF_GUESTS = item.NO_OF_GUESTS,
        //                BOOKING_DATE = item.BOOKING_DATE,
        //                BOOKING_STATUS = item.BOOKING_STATUS
        //            });
        //        }
        //    }

        //    StateHasChanged();
        //}
        public async Task DineinBookingById(int BOOKING_ID)
        {
            var result = await DineinServices.DINE_SLOT_BOOKING_BY_ID(BOOKING_ID);
            if (result != null)
            {
                DineInVm = result;
            }

            StateHasChanged();
        }

    }
}
