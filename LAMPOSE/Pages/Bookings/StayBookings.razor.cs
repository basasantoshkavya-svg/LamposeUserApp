using Blazored.LocalStorage;
using LAMPOSE.Services.StayInServices;
using LAMPOSE.Utilities;
using LAMPOSE.ViewModels.FoodViewModels;
using LAMPOSE.ViewModels.StayInViewModels;
using Microsoft.AspNetCore.Components;

namespace LAMPOSE.Pages.Bookings
{
    public partial class StayBookings
    {
        public List<BookingMasterViewModels> GridData = new List<BookingMasterViewModels>();
        StayRatingsViewModels RatingVm = new StayRatingsViewModels();

        [Inject] IBookingMasterServices BookingMasterServices { get; set; }
        [Inject] IStayRatingsServices StayRatingsServices  { get; set; }
        [Inject] ILocalStorageService localStorage { get; set; }
        [Inject] public NavigationManager NavigationManager { get; set; }
        [Parameter] public string BparaId { get; set; }
        [Parameter] public string Address_Id { get; set; }
        public int AddressId { get; set; }


        public int User_Id { get; set; }
        public int BackPara { get; set; }
        public Dictionary<int, int> SelectedRatings
            = new Dictionary<int, int>();

        public Dictionary<int, string> ReviewTexts
                    = new Dictionary<int, string>();
        public Dictionary<int, bool> IsReviewSubmitted
        = new Dictionary<int, bool>();

        protected override async Task OnInitializedAsync()
        {
            var token = await localStorage.GetItemAsync<string>("Lampose.Stay.Food.User_token");
            User_Id = JwtHelper.GetUserId(token);
            BackPara = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(BparaId));
            AddressId = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(Address_Id));

            await BookingList(0, User_Id, 0, null);
        }

        public async Task BookingList(int PROPERTY_ID, int USER_ID, int Flag_Id, string SearchText)
        {
            GridData = new List<BookingMasterViewModels>();
            var result = await BookingMasterServices.GETLIST_STP_BOOKING_MASTER(PROPERTY_ID, USER_ID, Flag_Id, SearchText);
            if (result != null)
            {
                foreach (var item in result)
                {
                    
                    GridData.Add(new BookingMasterViewModels()
                    {
                        BOOKING_ID = item.BOOKING_ID,
                        BOOKING_CODE = item.BOOKING_CODE,
                        PROPERTY_ID = item.PROPERTY_ID,
                        PROPERTYNAME = item.PROPERTYNAME,
                        USER_ID = item.USER_ID,
                        BOOKING_STATUS = item.BOOKING_STATUS,
                        BookingStatusName = item.BookingStatusName,
                        DURATION_DAYS = item.DURATION_DAYS,
                        DURATION_MONTHS = item.DURATION_MONTHS,
                        PRICE_CONFIRMATION = item.PRICE_CONFIRMATION,
                        SHARE_TYPE = item.SHARE_TYPE,
                        ADDRESS = item.ADDRESS,
                        AADHAR_number = item.AADHAR_number,
                        PURPOSE = item.PURPOSE,
                        IS_ACCEPTED = item.IS_ACCEPTED,
                        aadhar_image = item.aadhar_image,
                        IS_MESS = item.IS_MESS,
                        MESS_PRICE = item.MESS_PRICE,
                        FULLNAME = item.FULLNAME,
                        canclebookingId = item.canclebookingId,


                    });
                    await StayRatingById(item.BOOKING_ID);
                }

            }
            StateHasChanged();
        }

        public async Task<StayRatingsViewModels> StayRatingById(int BOOKING_ID)
        {
            var result = await StayRatingsServices.GET_REVIEWS_BY_ID(BOOKING_ID);

            //if (result != null)
            //{
            //    // Store existing rating
            //    SelectedRatings[BOOKING_ID] =
            //              Convert.ToInt32(result.RATING);
            //    // Store existing review text
            //    ReviewTexts[BOOKING_ID] = result.REVIEW_TEXT;
            //}
            if (result != null && result.REVIEW_ID > 0)
            {
                // Store rating
                SelectedRatings[BOOKING_ID]
                    = Convert.ToInt32(result.RATING);

                // Store review text
                ReviewTexts[BOOKING_ID]
                    = result.REVIEW_TEXT ?? "";

                // IMPORTANT
                IsReviewSubmitted[BOOKING_ID] = true;
            }

            return result;
        }

        private async Task StayRatings(BookingMasterViewModels item, int rating)
        {
            try
            {
             

                var Rating = new StayRatingsViewModels
                {
                    REVIEW_ID = 0,

                    PROPERTY_ID = item.PROPERTY_ID,

                    USER_ID = User_Id,

                    BOOKING_ID = item.BOOKING_ID,

                    RATING = rating,

                    REVIEW_TEXT =
                        ReviewTexts.ContainsKey(item.BOOKING_ID)
                        ? ReviewTexts[item.BOOKING_ID]
                        : "",

                    HELPFUL_COUNT = 0,

                    PROVIDER_RESPONSE = "",

                    OVERALL_RATING = rating,

                    CLEANLINESS_RATING = rating,

                    STAFF_RATING = rating,

                    FACILITIES_RATING = rating,

                    VALUE_RATING = rating,

                    REVIEW_TITLE = "",

                    IS_VERIFIED = 1,

                    IS_APPROVED = 1,

                    property_type_id = 0
                };

                var result =
                    await StayRatingsServices.ADDUPDATE_REVIEWS(Rating);

                if (result)
                {
                    await StayRatingById(item.BOOKING_ID);
                }
            }
            catch (Exception ex)
            {

            }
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
                23=> "cancelled",
               
                _ => "new"
            };
        }
         
        public async Task OpenBookingDetails( int bookingId)
        {
            var bookid = EncodeAndDecode.EncodeTo64(Convert.ToString(bookingId));
            var ParaId = EncodeAndDecode.EncodeTo64(Convert.ToString(BackPara));
            var Address_Id = EncodeAndDecode.EncodeTo64(Convert.ToString(AddressId));
            NavigationManager.NavigateTo($"/BookingConfirmation/{bookid}/{ParaId}/{Address_Id}");
        }
            
        public void Back()
        {

            if (BackPara == 1)
            {
                //var ParaId = EncodeAndDecode.EncodeTo64(Convert.ToString(1));
                //var Address_Id = EncodeAndDecode.EncodeTo64(Convert.ToString(0));
                NavigationManager.NavigateTo($"/Stay_Dashboard");/*/{ ParaId}/{ Address_Id}*/
            }
            else if (BackPara == 2)
            {
                //NavigationManager.NavigateTo($"/FoodDashboard/" +
                //    $"");
                var Address_Id = EncodeAndDecode.EncodeTo64(Convert.ToString(AddressId));

                NavigationManager.NavigateTo($"/Profile/{Address_Id}");
            }

        }

    }
}
