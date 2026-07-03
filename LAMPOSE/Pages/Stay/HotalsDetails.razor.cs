using Blazored.LocalStorage;
using Blazored.Toast.Services;
using LAMPOSE.Pages.Bookings;
using LAMPOSE.Services.CommonServices;
using LAMPOSE.Services.StayInServices;
using LAMPOSE.Utilities;
using LAMPOSE.ViewModels.CommonViewModels;
using LAMPOSE.ViewModels.StayInViewModels;
using Microsoft.AspNetCore.Components;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace LAMPOSE.Pages.Stay
{
    public partial class HotalsDetails
    {
        PropertyMasterViewModels PropertyMasterVM = new PropertyMasterViewModels();
        BookingMasterViewModels BookingVm = new BookingMasterViewModels();
        public List<ROOM_SHARING_TYPE> RoomList = new List<ROOM_SHARING_TYPE>();
        public List<DropDownViewModels> TypeDD = new List<DropDownViewModels>();
        public List<DropDownViewModels> StayTypeDD = new List<DropDownViewModels>();

        public List<MFViewModels> Messlsst = new List<MFViewModels>();
        //public List<CommonProcsViewModels> GridData = new List<CommonProcsViewModels>();
        public List<PropertyMasterViewModels> GridData = new List<PropertyMasterViewModels>();
        public List<Amenity_MappingViewModels> AmenityList = new List<Amenity_MappingViewModels>();
        [Inject] IPropertyMasterServices PropertyMasterServices { get; set; }
        [Inject] IStayTypeServices StayTypeServices { get; set; }
        [Inject] IAmenityMappingServices AmenityMappingServices { get; set; }
        [Inject] IShareTypeServices ShareTypeServices { get; set; }
        [Inject] IBookingMasterServices BookingMasterServices { get; set; }
        [Inject] ILoginServices LoginServices { get; set; }
        [Inject] public NavigationManager NavigationManager { get; set; }
        [Inject] public ILocalStorageService localStorage { get; set; }
        [Inject] IImageMasterServices ImageMasterServices { get; set; }
        [Parameter] public string ParaId { get; set; }
        //public int Id { get; set; }
        bool showMoreOffers = false;

        public int PROPERTY_ID { get; set; }
        public int User_Id { get; set; }
        public int RoomSharePrice { get; set; }
        public int MessPrice { get; set; }



        //public int SelectedShareTypeId { get; set; }
        //public int SelectedMessType { get; set; } = -1;
        public int SelectedStayMFID { get; set; }
        public int SelectedDurationID { get; set; }
        public List<DropDownViewModels> FilteredTypeDD = new List<DropDownViewModels>();
        protected override async Task OnInitializedAsync()
        {
            var token = await localStorage.GetItemAsync<string>("Lampose.Stay.Food.User_token");
            User_Id = JwtHelper.GetUserId(token);
            PROPERTY_ID = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(ParaId));
            if (PROPERTY_ID > 0)
            {
                await GetProperty_MasterById(PROPERTY_ID);
                await GetAmenityMappingByEntityId(PROPERTY_ID);
                await ShareTypeList(PROPERTY_ID);
                await StayType();
            }
        }


        public async Task HandleSumbit()
        {

            var BookForm = new BookingMasterViewModels()
            {

                BOOKING_ID = BookingVm.BOOKING_ID,
                //BOOKING_CODE = BookingVm.BOOKING_CODE,
                PROPERTY_ID = PROPERTY_ID,
                USER_ID = User_Id,
                BOOKING_STATUS = 18,
                DURATION_DAYS = BookingVm.DURATION_DAYS,
                DURATION_MONTHS = BookingVm.DURATION_MONTHS,
                PRICE_CONFIRMATION = total_price,
                SHARE_TYPE = BookingVm.SHARE_TYPE,
                //ADDRESS = BookingVm.ADDRESS,
                //AADHAR_number = BookingVm.AADHAR_number,
                //PURPOSE = BookingVm.PURPOSE,
                //IS_ACCEPTED = BookingVm.IS_ACCEPTED,
                //aadhar_image = BookingVm.aadhar_image,
                IS_MESS = BookingVm.IS_MESS,
                MESS_PRICE = MessPrice,
                FULLNAME = BookingVm.FULLNAME,
                canclebookingId = BookingVm.canclebookingId,
                PROPERTYNAME = BookingVm.PROPERTYNAME ?? "" ,
                BookingStatusName = BookingVm.BookingStatusName ?? "",
            };

            //var result = await BookingMasterServices.AddUpdate_Booking(BookForm);
            var bookingId = await BookingMasterServices.AddUpdate_Booking(BookForm);
            BookingVm.BOOKING_ID = bookingId;
            var BookId = EncodeAndDecode.EncodeTo64(Convert.ToString(BookingVm.BOOKING_ID));
            var PTypeId = EncodeAndDecode.EncodeTo64(Convert.ToString(PropertyMasterVM.PROPERTY_TYPE_ID));
            NavigationManager.NavigateTo($"/RequestSent/{BookId}/{PTypeId}");
            StateHasChanged();
        }

        void ToggleOffers()
        {
            showMoreOffers = !showMoreOffers;
        }
        public async Task ShareTypeList(int PROPERTY_ID)
        {
            RoomList = new List<ROOM_SHARING_TYPE>();

            var result = await ShareTypeServices.GetLIST_ROOM_SHARING_TYPE(PROPERTY_ID);

            if (result != null)
            {
                foreach (var item in result)
                {
                    RoomList.Add(new ROOM_SHARING_TYPE()
                    {
                        ROOM_SHARING_TYPE_ID = item.ROOM_SHARING_TYPE_ID,
                        PROPERTY_ID = item.PROPERTY_ID,
                        ROOM_TYPE_ID = item.ROOM_TYPE_ID,
                        SHARING_COST = item.SHARING_COST,
                        ACTIVE = item.ACTIVE
                    });
                }
            }

            StateHasChanged();
        }
        //public async Task MessList()
        //{
        //    Messlsst = new List<MFViewModels>();

        //    var result = await LoginServices.MessList();

        //    if (result != null)
        //    {
        //        foreach (var item in result)
        //        {
        //            Messlsst.Add(new MFViewModels()
        //            {
        //                MfId = item.MfId,
        //                ParameterValue = item.ParameterValue,
        //            });
        //        }
        //    }

        //    StateHasChanged();
        //}


        public void SelectMessType(int messType, int messprice)
        {
            //SelectedMessType = messType;

            BookingVm.IS_MESS = messType;
            MessPrice = messprice;
            StateHasChanged();
        }

        #region edit
        public async Task 
        
            GetProperty_MasterById(int PROPERTY_ID)
        {
            var result = await PropertyMasterServices.GetProperty_MasterById(PROPERTY_ID);

            if (result != null)
            {
                PropertyMasterVM = result;
                var images = await ImageMasterServices.GETLIST_IMAGES_MASTER(PROPERTY_ID);

                if (images != null)
                {
                    PropertyMasterVM.Images = images.ToList();
                }

                GridData.Clear();
                GridData.Add(PropertyMasterVM);
            }

            StateHasChanged();
        }
        //public async Task GetProperty_MasterById(int PROPERTY_ID)
        //{
        //    var result = await PropertyMasterServices.GetProperty_MasterById(PROPERTY_ID);
        //    if (result != null)
        //    {
        //        PropertyMasterVM = result;

        //        GridData.Clear();
        //        GridData.Add(PropertyMasterVM);

        //        //if (PropertyMasterVM.is_mess == 0)
        //        //{
        //        //    SelectedMessType = 0;
        //        //}
        //    }

        //    StateHasChanged();
        //}
        public async Task GetAmenityMappingByEntityId(int PROPERTY_ID)
        {
            var result = await AmenityMappingServices.GetListOf_AMENITYMAPPING(PROPERTY_ID);
            if (result != null && result.Any())
            {
                AmenityList = result.ToList();
            }
            StateHasChanged();
        }

        #endregion



        public async Task StayType()
        {
            var result = await LoginServices.GetShortStayTypeDD();
            StayTypeDD = new List<DropDownViewModels>();

            foreach (var item in result)
            {
                StayTypeDD.Add(new DropDownViewModels()
                {
                    Value = item.Value,
                    Lable = item.Lable,
                });
            }

            StateHasChanged();
        }

        public async Task OnStayTypeChange(ChangeEventArgs e)
        {
            try
            {
                BookingVm.DURATION_DAYS = 0;
                BookingVm.DURATION_MONTHS = 0;
                SelectedStayMFID = 0;
                RoomSharePrice = 0;
                monthprice = 0;
                BookingVm.SHARE_TYPE = 0;
                FilteredTypeDD = new List<DropDownViewModels>();
                if (!String.IsNullOrEmpty(e.Value.ToString()))
                {
                    SelectedStayMFID = Convert.ToInt32(e.Value);
                    var result = await StayTypeServices.GetStayType_DD(SelectedStayMFID);
                    FilteredTypeDD = new List<DropDownViewModels>();
                    if (result != null)
                    {
                        foreach (var item in result)
                        {
                            FilteredTypeDD.Add(new DropDownViewModels()
                            {
                                Value = item.Value,
                                Lable = item.Lable

                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                NavigationManager.NavigateTo($"Errorpage/{ex.Message}");
            }
            StateHasChanged();
        }
        public string Dmonths { get; set; }
        public int monthprice { get; set; }
        public async Task OnDurationChange(ChangeEventArgs e)
        {
            try
            {
                BookingVm.DURATION_DAYS = 0;
                BookingVm.DURATION_MONTHS = 0;
                if (String.IsNullOrEmpty(e.Value.ToString()))
                    return;

                int value = Convert.ToInt32(e.Value);

                if (SelectedStayMFID == 26)
                {
                    BookingVm.DURATION_DAYS = value;
                    await BasePrice(BookingVm.DURATION_DAYS, Convert.ToInt32(PropertyMasterVM.MIN_PRICE_PER_DAY));
                }
                else if (SelectedStayMFID == 27)
                {
                    BookingVm.DURATION_MONTHS = value;
                    Dmonths = FilteredTypeDD.FirstOrDefault(x => x.Value == value.ToString())?.Lable;
                    await BasePrice(Convert.ToInt32(Dmonths), monthprice);
                }
                
            }
            catch (Exception ex)
            {
                NavigationManager.NavigateTo($"Errorpage/{ex.Message}");
            }
            StateHasChanged();
        }

        //public async Task OnStayTypeChange(ChangeEventArgs e)
        //{
        //    try
        //    {
        //        // Reset second dropdown
        //        BookingVm.DURATION_DAYS = 0;
        //        FilteredTypeDD = new List<DropDownViewModels>();

        //        // Handle empty selection safely
        //        if (e.Value == null || string.IsNullOrWhiteSpace(e.Value.ToString()))
        //        {
        //            SelectedStayMFID = 0;
        //            StateHasChanged();
        //            return;
        //        }

        //        // Convert safely
        //        if (!int.TryParse(e.Value.ToString(), out int selectedId))
        //        {
        //            SelectedStayMFID = 0;
        //            StateHasChanged();
        //            return;
        //        }

        //        SelectedStayMFID = selectedId;

        //        // Call API
        //        var result = await StayTypeServices.GetStayType_DD(SelectedStayMFID);

        //        if (result != null)
        //        {
        //            foreach (var item in result)
        //            {
        //                FilteredTypeDD.Add(new DropDownViewModels()
        //                {
        //                    Value = item.Value,
        //                    Lable = item.Lable
        //                });
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine("ERROR: " + ex.Message); // better for debugging
        //    }

        //    StateHasChanged();
        //}


        #region CHECK AVAILABILITY
        private bool IsFormValid()
        {
            // Full Name required
            if (string.IsNullOrWhiteSpace(BookingVm.FULLNAME))
                return false;

            // Stay type required
            if (SelectedStayMFID == 0)
                return false;

            // Duration required
            if (BookingVm.DURATION_DAYS == 0 && BookingVm.DURATION_MONTHS == 0)
                return false;

            // Monthly stay -> share type required
            if (SelectedStayMFID == 27 && BookingVm.SHARE_TYPE == 0)
                return false;

            // Mess selection required when mess available
            if (PropertyMasterVM.is_mess == 1 && BookingVm.IS_MESS != 0 && BookingVm.IS_MESS != 1)
                return false;

            return true;
        }
        #endregion

        public async Task SelectShareType(int ROOM_SHARING_TYPE_ID, int PRICE)
        {
            BookingVm.SHARE_TYPE = ROOM_SHARING_TYPE_ID;
            await BasePrice(Convert.ToInt32(Dmonths), PRICE);
        }
        //public void MessType(MFViewModels item)
        //{
        //    SelectedMessType = item.MfId;
        //}
        public async Task BasePrice( int Duration , int price)
        {
            RoomSharePrice = Duration * price;
            if (SelectedStayMFID == 27)
            {
                monthprice = price;
            }
        }
        public async Task GoBack()
        {
            var PTypeId = EncodeAndDecode.EncodeTo64(Convert.ToString(PropertyMasterVM.PROPERTY_TYPE_ID));
            NavigationManager.NavigateTo($"/Stay/Stay_Hotels/{PTypeId}");
        }

        public int total_price => monthprice > 0 ? monthprice + MessPrice : RoomSharePrice + MessPrice;
    }
}
