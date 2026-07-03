using Blazored.LocalStorage;
using Blazored.Toast.Services;
using LAMPOSE.Services.StayInServices;
using LAMPOSE.Utilities;
using LAMPOSE.ViewModels.StayInViewModels;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;

namespace LAMPOSE.Pages.Stay
{
    public partial class Stay_Dashboard
    {
        PropertyTypeMasterViewModels PropertyTypeVM = new PropertyTypeMasterViewModels();
        //public List<CommonProcsViewModels> GridData = new List<CommonProcsViewModels>();
        public List<PropertyTypeMasterViewModels> GridData = new List<PropertyTypeMasterViewModels>();
        [Inject] IPropertyTypeMasterServices PropertyTypeMasterServices { get; set; }
        [Inject] IBookingMasterServices BookingMasterServices { get; set; }
        [Inject] ILocalStorageService localStorage { get; set; }
        [Inject] public NavigationManager NavigationManager { get; set; }
        public int USER_ID;
        public bool BookedDialogue { get; set; }
        protected override async Task OnInitializedAsync()
        {
            var token = await localStorage.GetItemAsync<string>("Lampose.Stay.Food.User_token");
            USER_ID = JwtHelper.GetUserId(token);
            await PropertyTypeList();
            await GET_BOOKING_LIST_STP_BOOKING_MASTER(USER_ID, 20);
        }
        public async Task PropertyTypeList()
        {
            GridData = new List<PropertyTypeMasterViewModels>();
            var result = await PropertyTypeMasterServices.GetPropertyTypeList();
            if (result != null)
            {
                foreach (var item in result)
                {

                    GridData.Add(new PropertyTypeMasterViewModels()
                    {
                        PROPERTY_TYPE_NAME = item.PROPERTY_TYPE_NAME,
                        PROPERTY_TYPE_ICON = item.PROPERTY_TYPE_ICON,
                        PROPERTY_TYPE_ID = item.PROPERTY_TYPE_ID

                    });
                }

            }
            StateHasChanged();
        }
        public async Task NavigateToStayHotels(int PropertyTypeId)
        {
            var PTypeId = EncodeAndDecode.EncodeTo64(Convert.ToString(PropertyTypeId));
            NavigationManager.NavigateTo($"/Stay/Stay_Hotels/{PTypeId}");
        }

        public int BookingCount { get; set; }

        public async Task GET_BOOKING_LIST_STP_BOOKING_MASTER( int USER_ID, int BOOKING_STATUS)
        {
            BookingCount = await BookingMasterServices .GET_BOOKING_LIST_STP_BOOKING_MASTER( USER_ID, BOOKING_STATUS);

            BookedDialogue = BookingCount > 0;

            StateHasChanged();
        }

        public async Task GoToBookingHistory()
        {
            var ParaId = EncodeAndDecode.EncodeTo64(Convert.ToString(1));
            var Address_Id = EncodeAndDecode.EncodeTo64(Convert.ToString(0));
            NavigationManager.NavigateTo($"/StayBookings/{ParaId}/{Address_Id}");
        }
        public async Task Profile()
        {
            var Addres_Id = EncodeAndDecode.EncodeTo64(Convert.ToString(0));

            NavigationManager.NavigateTo($"/Profile/{Addres_Id}");

        }

    }
}


