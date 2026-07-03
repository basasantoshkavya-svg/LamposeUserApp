using Blazored.LocalStorage;
using LAMPOSE.Services.CommonServices;
using LAMPOSE.Services.FoodServices;
using LAMPOSE.Services.StayInServices;
using LAMPOSE.Utilities;
using LAMPOSE.ViewModels.CommonViewModels;
using LAMPOSE.ViewModels.FoodViewModels;
using LAMPOSE.ViewModels.StayInViewModels;
using Microsoft.AspNetCore.Components;
using System.Reflection;
using System.Security.Cryptography;

namespace LAMPOSE.Pages.Profile
{
    public partial class Profile
    {
        UserMasterViewModels UserVM = new UserMasterViewModels();
        public List<UserMasterViewModels> GridData = new List<UserMasterViewModels>();
        public List<BookingMasterViewModels> BookingData = new List<BookingMasterViewModels>();
        public List<OrderMasterViewModels> Ordersdata = new List<OrderMasterViewModels>();
        public List<DINE_SLOT_BOOKING> Slotlist = new List<DINE_SLOT_BOOKING>();
        [Inject] IDineinServices DineinServices { get; set; }

        [Inject] IOrderStatusServices OrderStatusServices { get; set; }

        [Inject] IBookingMasterServices BookingMasterServices { get; set; }
        [Parameter] public string StayId { get; set; }
        [Parameter] public string FoodId { get; set; }
        [Parameter] public string ParaLocation { get; set; }
        [Parameter] public string Address_Id { get; set; }
        [Parameter] public string ParaId { get; set; }
        [Parameter] public string Rtypeid { get; set; }
        [Parameter] public string CouponId { get; set; }
        [Parameter] public string CartParaId { get; set; }
        public int Id { get; set; }
        public int RestTypeId { get; set; }
        public int COUPON_ID { get; set; }
        public int cpid { get; set; }
        public int AddressId { get; set; }
        public int User_Id { get; set; }
        int BookingCount = 0;
        int OrderCount = 0;
        int DineCount = 0;
        int SBack = 2; // this is for page navigation
        int FBack = 2; // this is for page navigation
        int FLBack = 2; // this is for page navigation


        public int ModuleId;
        [Inject] ILoginServices LoginServices { get; set; }
        [Inject] ILocalStorageService localStorage { get; set; }
        [Inject] public NavigationManager NavigationManager { get; set; }
        public int USER_ID;
        public int PROPERTY_ID;
        public int Flag_Id;
        public string SearchText;

        protected override async Task OnInitializedAsync()
        {
            var token = await localStorage.GetItemAsync<string>("Lampose.Stay.Food.User_token");
            USER_ID = JwtHelper.GetUserId(token);
            ModuleId = await localStorage.GetItemAsync<int>("moduleId");
            AddressId = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(Address_Id));

            //await GetUserDetails();
            await GetUser_ById(USER_ID);
            await BookingList( PROPERTY_ID, USER_ID, Flag_Id, SearchText);
            await OrderList( USER_ID);


        }




        #region SaveRestaurant
        public async Task HandleSumbit()
        {

            var UserForm = new UserMasterViewModels
            {
                UserID = USER_ID,
                User_Type_Id = UserVM.User_Type_Id,
                FirstName = UserVM.FirstName ?? "",
                LastName = UserVM.LastName ?? "",
                PhoneNumber = UserVM.PhoneNumber,
                Email = UserVM.Email,
                //DateOfBirth = UserVM.DateOfBirth,
                DateOfBirth = DateTime.Today,
                UserName = UserVM.UserName,
                Password = UserVM.Password,
                ProfileImage = UserVM.ProfileImage ?? "",
                Gender = UserVM.Gender ?? "",
                LoginTime = UserVM.LoginTime,
                IsEmailVerified = UserVM.IsEmailVerified,
                IsPhoneVerified = UserVM.IsPhoneVerified,
                
            };
            var result = await LoginServices.AddUpdateUser_MASTER(UserForm);

            StateHasChanged();
        }
        #endregion



        public async Task GetUser_ById(int USER_ID)
        {

            var result = await LoginServices.GetUser_ById(USER_ID);
            if (result != null)
            {
                UserVM = result;
            }

        }

        //public async Task ProfileList(int USER_ID)
        //{

        //    GridData = new List<UserMasterViewModels>();
        //    var result = await LoginServices.GetUser_List(USER_ID);
        //    if (result != null)
        //    {
        //        foreach (var item in result)
        //        {

        //            GridData.Add(new UserMasterViewModels()
        //            {
        //                UserID = item.UserID,
        //                UserName = item.UserName,
        //                Email = item.Email,
        //                PhoneNumber = item.PhoneNumber,


        //            });
        //        }

        //    }
        //    StateHasChanged();
        //}


        public async Task BookingList(int PROPERTY_ID, int USER_ID, int Flag_Id, string SearchText)
        {
            var result = await BookingMasterServices.GETLIST_STP_BOOKING_MASTER(PROPERTY_ID, USER_ID, Flag_Id, SearchText);

            if (result != null)
            {
                BookingData = result.ToList();
                BookingCount = BookingData.Count(x => x.BOOKING_STATUS == 21);
            }
            StateHasChanged();
        }


        public async Task OrderList(int USER_ID)
        {
            var result = await OrderStatusServices.GetListOfOrderMaster(USER_ID);
            if (result != null)
            {
                Ordersdata = result.ToList();
                OrderCount = Ordersdata.Count(x => x.ORDER_STATUS == 17);
            }
            StateHasChanged();
        }
        //public async Task DineSlotList(int USER_ID, int RESTAURANT_ID, DateTime? BOOKING_DATE)
        //{
        //    var result = await DineinServices.GetListDine_Bookings(USER_ID, 0, null);

        //    if (result != null)
        //    {
        //        Slotlist = result.ToList();
        //        DineCount = Slotlist.Count(x => x.BOOKING_STATUS == 1);

        //    }

        //    StateHasChanged();
        //}


        public void Back()
        {
            {
                //var ParaId = EncodeAndDecode.EncodeTo64(Convert.ToString(USER_ID));

                if (ModuleId == 1)
                {
                    NavigationManager.NavigateTo($"/Stay_Dashboard/");
                }
                else if (ModuleId == 2)
                {
                    var Address_Id = EncodeAndDecode.EncodeTo64(Convert.ToString(AddressId));
                    NavigationManager.NavigateTo($"/FoodDashboard/{Address_Id}");
                }
            }
        }

        private async Task Logout()
        {
            await localStorage.RemoveItemAsync("Lampose.Stay.Food.User_token");
            await localStorage.RemoveItemAsync("moduleId");

            NavigationManager.NavigateTo("/");
        }

        void GoToStayBookings()
        {
            var BparaId = EncodeAndDecode.EncodeTo64(SBack.ToString());
            var Address_Id = EncodeAndDecode.EncodeTo64(Convert.ToString(AddressId));


            NavigationManager.NavigateTo($"/StayBookings/{BparaId}/{Address_Id}");
        }
        void GoToFoodBookings()

        {
            var BparaId = EncodeAndDecode.EncodeTo64(FBack.ToString());
            var Address_Id = EncodeAndDecode.EncodeTo64(Convert.ToString(AddressId));


            NavigationManager.NavigateTo($"/FoodBookings/{BparaId}/{Address_Id}");
        }
        public async Task GoToSaveAddress()
        {
           var BparaId = EncodeAndDecode.EncodeTo64(FLBack.ToString());
            var RestId = EncodeAndDecode.EncodeTo64(Convert.ToString(0));
            var Rtypeid = EncodeAndDecode.EncodeTo64(Convert.ToString(0));
            var CouponId = EncodeAndDecode.EncodeTo64(Convert.ToString(0));
            var CartParaId = EncodeAndDecode.EncodeTo64(Convert.ToString(0));
            var Address_Id = EncodeAndDecode.EncodeTo64(Convert.ToString(AddressId));

            NavigationManager.NavigateTo($"/Locations/{BparaId}/{RestId}/{CouponId}/{Rtypeid}/{CartParaId}/{Address_Id}");

        }

    }

}
