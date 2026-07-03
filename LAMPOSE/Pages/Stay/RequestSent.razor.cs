using Blazored.LocalStorage;
using Blazored.Toast.Services;
using LAMPOSE.Services.CommonServices;
using LAMPOSE.Services.StayInServices;
using LAMPOSE.Utilities;
using LAMPOSE.ViewModels.CommonViewModels;
using LAMPOSE.ViewModels.StayInViewModels;
using Microsoft.AspNetCore.Components;

namespace LAMPOSE.Pages.Stay
{
    public partial class RequestSent : IDisposable
    {
        [Parameter] public string BookId { get; set; }
        public int BookingId { get; set; }
        BookingMasterViewModels BookingMasterVM = new BookingMasterViewModels();
        public List<BannersViewModels> BannerList = new List<BannersViewModels>();

        public List<CancelBookingViewModel> CancleRList = new List<CancelBookingViewModel>();
        public List<PropertyMasterViewModels> GridData = new List<PropertyMasterViewModels>();


        LoginViewModels loginViewModels = new LoginViewModels();
        [Inject] IBannersServices BannersServices { get; set; }

        [Inject] IPropertyMasterServices PropertyMasterServices { get; set; }
        [Inject] IImageMasterServices ImageMasterServices { get; set; }

        [Inject] public IToastService ToastService { get; set; } = default;
        [Inject] public ILoginServices LoginServices { get; set; }
        [Inject] IBookingMasterServices BookingMasterServices { get; set; }
        [Inject] public NavigationManager NavigationManager { get; set; }
        private int remainingSeconds = 180; // 3minutes
        private string timerDisplay = "05:00";

        private System.Threading.Timer? countdownTimer;
        private System.Threading.Timer? apiTimer;
        public int SelectedReason { get; set; }
        public bool RequestSentDialogue { get; set; }
        public bool NoVaccencyDialogue { get; set; }
        public bool TimerZeroDialogue { get; set; }
        [Parameter] public string PTypeId { get; set; }
        public int User_Id { get; set; }
        public int PROPERTY_ID { get; set; }
        public int PropertyTypeId { get; set; }
        public int MODULE_ID { get; set; }
        [Inject] public ILocalStorageService localStorage { get; set; }
        protected override async Task OnInitializedAsync()
        {
            var token = await localStorage.GetItemAsync<string>("Lampose.Stay.Food.User_token");
             MODULE_ID = await localStorage.GetItemAsync<int>("moduleId");
            User_Id = JwtHelper.GetUserId(token);
            BookingId = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(BookId));
            PropertyTypeId = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(PTypeId));
            StartCountdown();
            RequestSentDialogue = true;
            StartApiPolling();
            ComplainsList();
            await PropertyMasterList(User_Id, PropertyTypeId);
            await BannersList(MODULE_ID);
        }
        #region Timer
        private void StartCountdown()
        {
            countdownTimer = new System.Threading.Timer(async _ =>
            {
                if (remainingSeconds <= 0)
                {
                    countdownTimer?.Dispose();
                    return;
                }

                remainingSeconds--;

                var minutes = remainingSeconds / 60;
                var seconds = remainingSeconds % 60;

                timerDisplay = $"{minutes:D2}:{seconds:D2}";

                await InvokeAsync(StateHasChanged);

            }, null, 0, 1000);
        }
        private bool IsPolling = true;

        private void StartApiPolling()
        {
            apiTimer = new System.Threading.Timer(async _ =>
            {
                if (!IsPolling)
                    return;

                try
                {
                    await BokingMasterById(BookingId);

                    await InvokeAsync(StateHasChanged);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Polling Error : " + ex.Message);

                    IsPolling = false;

                    apiTimer?.Dispose();
                }

            }, null, 0, 3000);
        }
        //private void StartApiPolling()
        //{
        //    apiTimer = new System.Threading.Timer(async _ =>
        //    {
        //        await BokingMasterById(BookingId);

        //        await InvokeAsync(StateHasChanged);

        //    }, null, 0, 3000);
        //}

        public void Dispose()
        {
            IsPolling = false;

            countdownTimer?.Dispose();

            apiTimer?.Dispose();
        }
        #endregion
        //public async Task BokingMasterById(int BookingId)
        //{
        //    var result = await BookingMasterServices.BOOKING_MASTER_BYID(BookingId);
        //    if (result != null)
        //    {
        //        BookingMasterVM = result;
        //        if (BookingMasterVM.BOOKING_STATUS == 23 && BookingMasterVM.canclebookingId == 0)
        //        {
        //            RequestSentDialogue = false;
        //            NoVaccencyDialogue = true;
        //            TimerZeroDialogue = false;
        //        }
        //        if (remainingSeconds == 00)
        //        {
        //            RequestSentDialogue = false;
        //            NoVaccencyDialogue = false;
        //            TimerZeroDialogue = true;
        //        }
        //    }
        //}

        public async Task BokingMasterById(int BookingId)
        {
            try
            {
                var result = await BookingMasterServices.BOOKING_MASTER_BYID(BookingId);

                if (result != null)
                {
                    BookingMasterVM = result;

                    if (BookingMasterVM.BOOKING_STATUS == 23 &&
                        BookingMasterVM.canclebookingId == 0)
                    {
                        RequestSentDialogue = false;
                        NoVaccencyDialogue = true;
                        TimerZeroDialogue = false;
                    }

                    if (remainingSeconds == 0)
                    {
                        RequestSentDialogue = false;
                        NoVaccencyDialogue = false;
                        TimerZeroDialogue = true;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("API ERROR : " + ex.Message);
            }
        }
        public async Task HandleSumbit(int bookingstatusid, int bookingid)
        {


            if (bookingstatusid == 20)
            {
                loginViewModels.PhoneNumber = BookingMasterVM.UserNumber;

                var result1 = await LoginServices.SendOTPAsync(loginViewModels.PhoneNumber);

                if (result1 == null || result1 == "FAILED" || result1.StartsWith("ERROR"))
                {
                    ToastService.ShowError("Failed to send OTP");
                }
                else
                {

                    BookingMasterVM.BOOKING_STATUS = bookingstatusid;
                    BookingMasterVM.aadhar_image = "";
                    BookingMasterVM.canclebookingId = SelectedReason;
                    BookingMasterVM.PROPERTYNAME = "";
                    BookingMasterVM.BookingStatusName = "";
                    BookingMasterVM.VerificationPin = Convert.ToInt32(result1);
                    var result = await BookingMasterServices.AddUpdate_Booking(BookingMasterVM);

                    var bookid = EncodeAndDecode.EncodeTo64(Convert.ToString(bookingid));
                    var ParaId = EncodeAndDecode.EncodeTo64(Convert.ToString(1));
                    var Address_Id = EncodeAndDecode.EncodeTo64(Convert.ToString(0));
                    NavigationManager.NavigateTo($"/BookingConfirmation/{bookid}/{ParaId}/{Address_Id}");

                }




            }
            if (bookingstatusid == 23)
            {
                var ParaId = EncodeAndDecode.EncodeTo64(Convert.ToString(BookingMasterVM.PROPERTY_ID));
                NavigationManager.NavigateTo($"/HotalsDetails/{ParaId}");
            }

            StateHasChanged();
        }

        //public async Task HandleSumbit(int bookingstatusid, int bookingid)
        //{

        //    BookingMasterVM.BOOKING_STATUS = bookingstatusid;
        //    BookingMasterVM.aadhar_image = "";
        //    BookingMasterVM.canclebookingId = SelectedReason;
        //    BookingMasterVM.PROPERTYNAME = "";
        //    BookingMasterVM.BookingStatusName = "";
        //    var result = await BookingMasterServices.AddUpdate_Booking(BookingMasterVM);
        //    if (bookingstatusid == 20)
        //    {
        //        var ParaId = EncodeAndDecode.EncodeTo64(Convert.ToString(BookingMasterVM.PROPERTY_ID));
        //        NavigationManager.NavigateTo($"/BookingConfirmation/{ParaId}");
        //    }
        //    if (bookingstatusid == 23)
        //    {
        //        var ParaId = EncodeAndDecode.EncodeTo64(Convert.ToString(BookingMasterVM.PROPERTY_ID));
        //        NavigationManager.NavigateTo($"/HotalsDetails/{ParaId}");
        //    }

        //    StateHasChanged();
        //}

        public async Task ComplainsList()
        {
            CancleRList.Clear();

            var result = await BookingMasterServices.CancelBooking();
            if (result != null)
            {
                foreach (var item in result)
                {
                    CancleRList.Add(new CancelBookingViewModel()
                    {
                        CancelBookingId = item.CancelBookingId,
                        REASONS = item.REASONS,
                    });
                }
            }

            StateHasChanged();
        }

        //public async Task ComplainsList()
        //{
        //    var result = await BookingMasterServices.CancelBooking();
        //    if (result != null)
        //    {
        //        foreach (var item in result)
        //        {

        //            CancleRList.Add(new CancelBookingViewModel()
        //            {
        //                CancelBookingId = item.CancelBookingId,
        //                REASONS = item.REASONS,

        //            });
        //        }

        //    }
        //    StateHasChanged();
        //}

        public async Task PropertyMasterList(int USER_ID, int PROPERTY_TYPE_ID)
        {
            GridData = new List<PropertyMasterViewModels>();

            // Step 1: Get all properties
            var result = await PropertyMasterServices.GetProperty_MasterList(USER_ID, PROPERTY_TYPE_ID);

            // Step 2: Get ALL images at once (IMPORTANT CHANGE)
            var allImages = await ImageMasterServices.GETLIST_IMAGES_MASTER(0);

            if (result != null)
            {
                foreach (var item in result)
                {
                    var propertyItem = new PropertyMasterViewModels()
                    {
                        PROPERTY_ID = item.PROPERTY_ID,
                        PROPERTY_TYPE_ID = item.PROPERTY_TYPE_ID,
                        PROPERTY_NAME = item.PROPERTY_NAME,
                        PROPERTY_CATEGORY = item.PROPERTY_CATEGORY,
                        GENDER_TYPE = item.GENDER_TYPE,
                        ADDRESS = item.ADDRESS,
                        CITY = item.CITY,
                        STATE = item.STATE,
                        PINCODE = item.PINCODE,
                        LATITUDE = item.LATITUDE,
                        LONGITUDE = item.LONGITUDE,
                        DISTANCE_FROM_CITY_CENTER = item.DISTANCE_FROM_CITY_CENTER,
                        MIN_PRICE_PER_DAY = item.MIN_PRICE_PER_DAY,
                        MIN_PRICE_PER_MONTH = item.MIN_PRICE_PER_MONTH,
                        MIN_PRICE = item.MIN_PRICE,
                        MAX_PRICE = item.MAX_PRICE,
                        SECURITY_DEPOSIT = item.SECURITY_DEPOSIT,
                        TOTAL_ROOMS = item.TOTAL_ROOMS,
                        AVAILABLE_ROOMS = item.AVAILABLE_ROOMS,
                        CAPACITY = item.CAPACITY,
                        DESCRIPTION = item.DESCRIPTION,
                        AVERAGE_RATING = item.AVERAGE_RATING,
                        TOTAL_REVIEWS = item.TOTAL_REVIEWS,
                        AVAILABILITY_STATUS = item.AVAILABILITY_STATUS,
                        IS_VERIFIED = item.IS_VERIFIED,
                        LANDMARK = item.LANDMARK,
                        CHECK_IN_TIME = item.CHECK_IN_TIME,
                        CHECK_OUT_TIME = item.CHECK_OUT_TIME,
                        MIN_STAY_DAYS = item.MIN_STAY_DAYS,
                        IMAGE_URL = item.IMAGE_URL,
                        ADDRESS_LINE1 = item.ADDRESS_LINE1,
                        ADDRESS_LINE2 = item.ADDRESS_LINE2,
                        OWNER_NAME = item.OWNER_NAME,
                        PHONE_NUMBER = item.PHONE_NUMBER,
                        EMAIL = item.EMAIL,
                        PAN = item.PAN,
                        ZONE_ID = item.ZONE_ID,
                        GST_NUMBER = item.GST_NUMBER,
                        GROUP_ID = item.GROUP_ID,
                        USER_ID = item.USER_ID,
                        is_fav = item.is_fav,
                        is_mess = item.is_mess,
                        mess_price = item.mess_price,
                        Favourites_id = item.Favourites_id,
                        favstatus = item.favstatus,
                    };

                    // Step 3: Filter images from already loaded list (VERY FAST)
                    if (allImages != null)
                    {
                        propertyItem.Images = allImages
                            .Where(x => x.PROPERTY_ID == item.PROPERTY_ID)
                            .ToList();
                    }

                    GridData.Add(propertyItem);
                }
            }

            StateHasChanged();
        }
      

        public void Back()
        {
            var PTypeId = EncodeAndDecode.EncodeTo64(Convert.ToString(PropertyTypeId));

            NavigationManager.NavigateTo($"/Stay/Stay_Hotels/{PTypeId}");
        }
        #region sTtus chage
        private int AnimatedStep = 2;

        private bool AnimationStarted = false;

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (BookingMasterVM.BOOKING_STATUS == 19 && !AnimationStarted)
            {
                AnimationStarted = true;

                await AnimateSteps();
            }
        }

        private async Task AnimateSteps()
        {
            AnimatedStep = 2;
            await InvokeAsync(StateHasChanged);

            await Task.Delay(500);

            AnimatedStep = 3;
            await InvokeAsync(StateHasChanged);

            await Task.Delay(500);

            AnimatedStep = 4;
            await InvokeAsync(StateHasChanged);

            await Task.Delay(500);

            AnimatedStep = 5;
            await Task.Delay(500);
            await InvokeAsync(StateHasChanged);
            AnimatedStep = 6;
            await InvokeAsync(StateHasChanged);
        }

        private string GetStepClass(int step)
        {
            // STATUS = 18
            if (BookingMasterVM.BOOKING_STATUS == 18)
            {
                return step switch
                {
                    1 => "done",
                    2 => "pulse",
                    _ => "inactive"
                };
            }

            // STATUS = 19
            if (BookingMasterVM.BOOKING_STATUS == 19)
            {
                if (step <= AnimatedStep)
                    return "done";

                return "inactive";
            }

            return "inactive";
        }

        private string GetStepIcon(int step)
        {
            var stepClass = GetStepClass(step);

            if (stepClass == "done")
                return "bi-check-lg";

            if (stepClass == "pulse")
                return "bi-clock";

            return step switch
            {
                3 => "bi-eye",
                4 => "bi-door-open",
                5 => "bi-telephone",
                _ => "bi-check-lg"
            };
        }

        #endregion

        public async Task BannersList(int MODULE_ID)
        {
            BannerList = new List<BannersViewModels>();

            var result = await BannersServices.GET_AD_FD_BANNERS(MODULE_ID);

            if (result != null && result.Any())
            {
                BannerList = result.ToList();


            }

            StateHasChanged();
        }

        private string GetBannerClass(int index)
        {
            int bannerIndex = Convert.ToInt32(index);

            switch (bannerIndex % 5)
            {
                case 0:
                    return "banner-green";

                case 1:
                    return "banner-orange";

                case 2:
                    return "banner-blue";

                case 3:
                    return "banner-pink";

                case 4:
                    return "banner-purple";

                default:
                    return "banner-green";
            }
        }
    }
}
