using Blazored.Toast.Services;
using LAMPOSE.Pages.Bookings;
using LAMPOSE.Services.CommonServices;
using LAMPOSE.Services.StayInServices;
using LAMPOSE.Utilities;
using LAMPOSE.ViewModels.CommonViewModels;
using LAMPOSE.ViewModels.StayInViewModels;
using Microsoft.AspNetCore.Components;
using System.Globalization;
namespace LAMPOSE.Pages.Stay
{
    public partial class BookingConfirmation
    {
        [Parameter] public string bookid { get; set; }
        [Parameter] public string ParaId { get; set; }
        [Parameter] public string Address_Id { get; set; }
        [Inject] public ILoginServices LoginServices { get; set; } = default!;
        [Inject] IToastService ToastService { get; set; } = default!;
        [Inject] public NavigationManager NavigationManager { get; set; }
        public int BookingId { get; set; }
        public int AddressId { get; set; }
        public int PageBackId { get; set; }
        BookingMasterViewModels BookingMasterVM = new BookingMasterViewModels();
        [Inject] IBookingMasterServices BookingMasterServices { get; set; }
        protected override async Task OnInitializedAsync()
        {
            //var token = await localStorage.GetItemAsync<string>("Lampose.Stay.Food.User_token");
            //User_Id = JwtHelper.GetUserId(token);
            BookingId = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(bookid));
            PageBackId = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(ParaId));  // PageBackId = 1 it comes from requestsent page PageBackId = 2 it comes from staybookings
            AddressId = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(Address_Id));
            await BokingMasterById(BookingId);

        }

        public async Task BokingMasterById(int BookingId)
        {
            var result = await BookingMasterServices.BOOKING_MASTER_BYID(BookingId);
            if (result != null)
            {
                BookingMasterVM = result;
                //VerifyPin = BookingMasterVM.VerificationPin;
            }
        }


        public async Task resendOtp()
        {
            try
            {
                // CLEAR OLD PIN FIRST
                BookingMasterVM.VerificationPin = 0;

                StateHasChanged();

                var result =
                    await LoginServices
                        .SendOTPAsync(BookingMasterVM.UserNumber);

                if (string.IsNullOrEmpty(result)
                    || result == "FAILED"
                    || result.StartsWith("ERROR"))
                {
                    ToastService.ShowError(
                        "Failed to resend OTP. Please try again.");
                }
                else
                {
                    BookingMasterVM.VerificationPin = Convert.ToInt32(result);

                    BookingMasterVM.aadhar_image = "";
                    BookingMasterVM.PROPERTYNAME = "";
                    BookingMasterVM.BookingStatusName = "";
                    var result1 = await BookingMasterServices.AddUpdate_Booking(BookingMasterVM);

                    StateHasChanged();
                }
            }
            catch (Exception ex)
            {
                ToastService.ShowError(
                    $"Error: {ex.Message}");
            }
        }

        public void Back()
        {
            var ParaId = EncodeAndDecode.EncodeTo64(Convert.ToString(PageBackId));
            var Address_Id = EncodeAndDecode.EncodeTo64(Convert.ToString(AddressId));

            NavigationManager.NavigateTo($"/StayBookings/{ParaId}/{Address_Id}");
        }



        string GetStatusClass(int status)
        {
            return status switch
            {
                18 => "new",
                19 => "pending",
                20 => "confirmed",
                21 => "confirmed",
                22 => "left",
                23 => "cancelled",

                _ => "new"
            };
        }

    }
}
