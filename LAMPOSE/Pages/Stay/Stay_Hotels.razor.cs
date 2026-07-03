using Blazored.LocalStorage;
using LAMPOSE.Services.CommonServices;
using LAMPOSE.Services.StayInServices;
using LAMPOSE.Utilities;
using LAMPOSE.ViewModels.CommonViewModels;
using LAMPOSE.ViewModels.StayInViewModels;
using Microsoft.AspNetCore.Components;
using System;
using System.Net;

namespace LAMPOSE.Pages.Stay
{
    public partial class Stay_Hotels
    {

        PropertyMasterViewModels PropertyMasterVM = new PropertyMasterViewModels();
        ImageMasterViewModels ImageVm = new ImageMasterViewModels();
        FavouritesViewModels favouritevm = new FavouritesViewModels();
        //public List<CommonProcsViewModels> GridData = new List<CommonProcsViewModels>();
        public List<PropertyMasterViewModels> GridData = new List<PropertyMasterViewModels>();
        public List<ImageMasterViewModels> ImageLst = new List<ImageMasterViewModels>();
        public List<BannersViewModels> BannerList = new List<BannersViewModels>();

        [Inject] IPropertyMasterServices PropertyMasterServices { get; set; }
        [Inject] IImageMasterServices ImageMasterServices { get; set; }
        [Inject] IFavouritesServices FavouritesServices { get; set; }
        [Inject] public NavigationManager NavigationManager { get; set; }
        [Inject] public ILocalStorageService localStorage { get; set; }
        [Inject] IBannersServices BannersServices { get; set; }

        [Parameter] public string PTypeId { get; set; }
        public int User_Id { get; set; }
        public int PROPERTY_ID { get; set; }
        public int PropertyTypeId { get; set; }
        int MODULE_ID = 1;    //Stay module_id 
      
        protected override async Task OnInitializedAsync()
        {
            PropertyTypeId = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(PTypeId));
            var token = await localStorage.GetItemAsync<string>("Lampose.Stay.Food.User_token");
            User_Id = JwtHelper.GetUserId(token);
           
            await PropertyMasterList(User_Id, PropertyTypeId);
            await LoadAll();
            await BannersList(MODULE_ID);

        }


        //public async Task PropertyMasterList(int USER_ID)
        //{
        //    GridData = new List<PropertyMasterViewModels>();
        //    var result = await PropertyMasterServices.GetProperty_MasterList( USER_ID);
        //    if (result != null)
        //    {
        //        foreach (var item in result)
        //        {

        //            GridData.Add(new PropertyMasterViewModels()
        //            {


        //                PROPERTY_ID = item.PROPERTY_ID,
        //                PROPERTY_TYPE_ID = item.PROPERTY_TYPE_ID,
        //                PROPERTY_NAME = item.PROPERTY_NAME,
        //                PROPERTY_CATEGORY = item.PROPERTY_CATEGORY,
        //                GENDER_TYPE = item.GENDER_TYPE,
        //                ADDRESS = item.ADDRESS,
        //                CITY = item.CITY,
        //                STATE = item.STATE,
        //                PINCODE = item.PINCODE,
        //                LATITUDE = item.LATITUDE,
        //                LONGITUDE = item.LONGITUDE,
        //                DISTANCE_FROM_CITY_CENTER = item.DISTANCE_FROM_CITY_CENTER,
        //                MIN_PRICE_PER_DAY = item.MIN_PRICE_PER_DAY,
        //                MIN_PRICE_PER_MONTH = item.MIN_PRICE_PER_MONTH,
        //                MIN_PRICE = item.MIN_PRICE,
        //                MAX_PRICE = item.MAX_PRICE,
        //                SECURITY_DEPOSIT = item.SECURITY_DEPOSIT,
        //                TOTAL_ROOMS = item.TOTAL_ROOMS,
        //                AVAILABLE_ROOMS = item.AVAILABLE_ROOMS,
        //                CAPACITY = item.CAPACITY,
        //                DESCRIPTION = item.DESCRIPTION,
        //                AVERAGE_RATING = item.AVERAGE_RATING,
        //                TOTAL_REVIEWS = item.TOTAL_REVIEWS,
        //                AVAILABILITY_STATUS = item.AVAILABILITY_STATUS,
        //                IS_VERIFIED = item.IS_VERIFIED,
        //                LANDMARK = item.LANDMARK,
        //                CHECK_IN_TIME = item.CHECK_IN_TIME,
        //                CHECK_OUT_TIME = item.CHECK_OUT_TIME,
        //                MIN_STAY_DAYS = item.MIN_STAY_DAYS,
        //                IMAGE_URL = item.IMAGE_URL,
        //                ADDRESS_LINE1 = item.ADDRESS_LINE1,
        //                ADDRESS_LINE2 = item.ADDRESS_LINE2,
        //                OWNER_NAME = item.OWNER_NAME,
        //                PHONE_NUMBER = item.PHONE_NUMBER,
        //                EMAIL = item.EMAIL,
        //                PAN = item.PAN,
        //                ZONE_ID = item.ZONE_ID,
        //                GST_NUMBER = item.GST_NUMBER,
        //                GROUP_ID = item.GROUP_ID,
        //                USER_ID = item.USER_ID,
        //                is_fav = item.is_fav,
        //                is_mess= item.is_mess,
        //                mess_price=item.mess_price,
        //                Favourites_id = item.Favourites_id,
        //                favstatus = item.favstatus,
        //            });
        //        }

        //    }
        //    StateHasChanged();
        //}



        public async Task PropertyMasterList(int USER_ID ,int PROPERTY_TYPE_ID)
        {
            GridData = new List<PropertyMasterViewModels>();

            // Step 1: Get all properties
            var result = await PropertyMasterServices.GetProperty_MasterList(USER_ID, PROPERTY_TYPE_ID);
            result = result?.Where(x => x.IS_VERIFIED == 1).ToList();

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

        }

        //public async Task PropertyMasterList(int USER_ID)
        //{
        //    GridData = new List<PropertyMasterViewModels>();
        //    var result = await PropertyMasterServices.GetProperty_MasterList(USER_ID);

        //    if (result != null)
        //    {
        //        foreach (var item in result)
        //        {
        //            var propertyItem = new PropertyMasterViewModels()
        //            {
        //                PROPERTY_ID = item.PROPERTY_ID,
        //                PROPERTY_TYPE_ID = item.PROPERTY_TYPE_ID,
        //                PROPERTY_NAME = item.PROPERTY_NAME,
        //                PROPERTY_CATEGORY = item.PROPERTY_CATEGORY,
        //                GENDER_TYPE = item.GENDER_TYPE,
        //                ADDRESS = item.ADDRESS,
        //                CITY = item.CITY,
        //                STATE = item.STATE,
        //                PINCODE = item.PINCODE,
        //                LATITUDE = item.LATITUDE,
        //                LONGITUDE = item.LONGITUDE,
        //                DISTANCE_FROM_CITY_CENTER = item.DISTANCE_FROM_CITY_CENTER,
        //                MIN_PRICE_PER_DAY = item.MIN_PRICE_PER_DAY,
        //                MIN_PRICE_PER_MONTH = item.MIN_PRICE_PER_MONTH,
        //                MIN_PRICE = item.MIN_PRICE,
        //                MAX_PRICE = item.MAX_PRICE,
        //                SECURITY_DEPOSIT = item.SECURITY_DEPOSIT,
        //                TOTAL_ROOMS = item.TOTAL_ROOMS,
        //                AVAILABLE_ROOMS = item.AVAILABLE_ROOMS,
        //                CAPACITY = item.CAPACITY,
        //                DESCRIPTION = item.DESCRIPTION,
        //                AVERAGE_RATING = item.AVERAGE_RATING,
        //                TOTAL_REVIEWS = item.TOTAL_REVIEWS,
        //                AVAILABILITY_STATUS = item.AVAILABILITY_STATUS,
        //                IS_VERIFIED = item.IS_VERIFIED,
        //                LANDMARK = item.LANDMARK,
        //                CHECK_IN_TIME = item.CHECK_IN_TIME,
        //                CHECK_OUT_TIME = item.CHECK_OUT_TIME,
        //                MIN_STAY_DAYS = item.MIN_STAY_DAYS,
        //                IMAGE_URL = item.IMAGE_URL,
        //                ADDRESS_LINE1 = item.ADDRESS_LINE1,
        //                ADDRESS_LINE2 = item.ADDRESS_LINE2,
        //                OWNER_NAME = item.OWNER_NAME,
        //                PHONE_NUMBER = item.PHONE_NUMBER,
        //                EMAIL = item.EMAIL,
        //                PAN = item.PAN,
        //                ZONE_ID = item.ZONE_ID,
        //                GST_NUMBER = item.GST_NUMBER,
        //                GROUP_ID = item.GROUP_ID,
        //                USER_ID = item.USER_ID,
        //                is_fav = item.is_fav,
        //                is_mess = item.is_mess,
        //                mess_price = item.mess_price,
        //                Favourites_id = item.Favourites_id,
        //                favstatus = item.favstatus,
        //            };

        //            var images = await ImageMasterServices.GETLIST_IMAGES_MASTER(item.PROPERTY_ID);

        //            if (images != null)
        //            {
        //                propertyItem.Images = images.ToList();
        //            }

        //            GridData.Add(propertyItem);
        //        }
        //    }

        //    StateHasChanged();
        //}

        public async Task ImageList(int PROPERTY_ID)
        {
            ImageLst = new List<ImageMasterViewModels>();
            var result = await ImageMasterServices.GETLIST_IMAGES_MASTER(PROPERTY_ID);
            if (result != null)
            {
                foreach (var item in result)
                {

                    ImageLst.Add(new ImageMasterViewModels()
                    {


                        IMAGE_ID = item.IMAGE_ID,
                        PROPERTY_ID = item.PROPERTY_ID,
                        IMAGE_URL = item.IMAGE_URL,
                        

                    });
                }

            }
            StateHasChanged();
        }
       


        public void GoToHotalDetails(int id)
        {

            var ParaId = EncodeAndDecode.EncodeTo64(Convert.ToString(id));
            NavigationManager.NavigateTo($"/HotalsDetails/{ParaId}");

        }


        private async Task ToggleFavourite(PropertyMasterViewModels item)
        {
                var favourite = new FavouritesViewModels
                {
                    Favourites_id = item.Favourites_id,
                    user_id = User_Id,
                    module_id = 1, // module id 1 mean sit is stayin ,id stored in AD_MF_MASTER table                        
                    Reference_id = item.PROPERTY_ID,
                    Reference_type_id = item.PROPERTY_TYPE_ID,
                    STATUS = item.favstatus == 1 ? 0 : 1,
                };

                var result = await FavouritesServices.ADDUPDATE_Favourites(favourite);
                await PropertyMasterList(User_Id, PropertyTypeId);
           
        }
        public async Task BannersList(int MODULE_ID)
        {

            BannerList = new List<BannersViewModels>();
            var result = await BannersServices.GET_AD_FD_BANNERS(MODULE_ID);


            if (result != null)
            {
                BannerList = result.ToList();
                card = 0;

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




        public void Back()
        {
            NavigationManager.NavigateTo("/Stay_Dashboard");
        }

        public async Task Getfavorite_ById(int Favourites_id)
        {
            var result = await FavouritesServices.FAVOURITE_BY_ID(Favourites_id);
            if (result != null)
            {
            }

            StateHasChanged();
        }
        public void GoToList()
        {
            var PTypeId = EncodeAndDecode.EncodeTo64(Convert.ToString(PropertyTypeId));
            NavigationManager.NavigateTo($"/Stay/WishList/{PTypeId}");
        }

        #region FilterSearch
        int? SelectedGenderSingle;
        int? SelectedSharingSingle;
        int? SelectedPriceSingle;

        List<int> SelectedGenders = new();
        List<int> SelectedSharing = new();

        decimal? SelectedMinPrice;
        decimal? SelectedMaxPrice;

        string SearchText = "";
        public int ActiveTab = 1;


        HostelFiltersAndListViewModel Model = new();
        string GetTabId(int value)
        {
            return value switch
            {
                1 => "#gender",
                2 => "#sharing",
                3 => "#price",
                _ => "#gender"
            };
        }

        void OnGenderChange(ChangeEventArgs e, int value)
        {
            bool isChecked = e.Value != null && (bool)e.Value;

            if (value == 0)
            {
                SelectedGenders.Clear();
                return;
            }

            if (isChecked)
            {
                SelectedGenders.Remove(0);
                if (!SelectedGenders.Contains(value))
                    SelectedGenders.Add(value);
            }
            else
            {
                SelectedGenders.Remove(value);
            }
        }
        void OnSharingChange(ChangeEventArgs e, int value)
        {
            bool isChecked = e.Value != null && (bool)e.Value;

            if (value == 0)
            {
                SelectedSharing.Clear();
                return;
            }

            if (isChecked)
            {
                SelectedSharing.Remove(0);
                if (!SelectedSharing.Contains(value))
                    SelectedSharing.Add(value);
            }
            else
            {
                SelectedSharing.Remove(value);
            }
        }
        void OnPriceChange(decimal min, decimal? max)
        {
            if (min == 0)
            {
                SelectedMinPrice = null;
                SelectedMaxPrice = null;
            }
            else
            {
                SelectedMinPrice = min;
                SelectedMaxPrice = max;
            }
        }

        async Task ApplyFilters()
        {

            SelectedGenders = SelectedGenders.Where(x => x != 0).ToList();

            SelectedSharing = SelectedSharing.Where(x => x != 0).ToList();


            if (SelectedMinPrice == 0)
            {
                SelectedMinPrice = null;
                SelectedMaxPrice = null;
            }

            await LoadAll();
        }


        async Task OnSearch(ChangeEventArgs e)
        {
            SearchText = e.Value?.ToString();

            await LoadList();

            StateHasChanged();
        }
        async Task ClearFilters()
        {
            SelectedGenders.Clear();
            SelectedSharing.Clear();

            SelectedGenderSingle = null;
            SelectedSharingSingle = null;
            SelectedPriceSingle = null;

            SelectedMinPrice = null;
            SelectedMaxPrice = null;

            SearchText = "";

            await LoadAll();
        }
        async Task LoadAll()
        {
           // await LoadList();
            await LoadFilters();

            StateHasChanged();
        }
        async Task LoadList()
        {

            string gender = SelectedGenders.Any() ? string.Join(",", SelectedGenders) : "0";
            string sharing = SelectedSharing.Any() ? string.Join(",", SelectedSharing) : "0";

            string min = (SelectedMinPrice ?? 0).ToString();
            string max = (SelectedMaxPrice ?? 0).ToString();

            string search = string.IsNullOrEmpty(SearchText) ? null : SearchText;

            var result = await PropertyMasterServices.Property_Master_Filter_List(
                User_Id,
                PropertyTypeId,
                gender,
                sharing,
                min,
                max,
                search
            );
            result = result?.Where(x => x.IS_VERIFIED == 1).ToList();
            //Console.WriteLine($"Records Returned: {result?.Count()}");
            var duplicateProperties = result?
            .GroupBy(x => x.PROPERTY_ID)
            .Where(g => g.Count() > 1)
            .ToList();

            Console.WriteLine($"Duplicate Properties: {duplicateProperties?.Count()}");
            var allImages = await ImageMasterServices.GETLIST_IMAGES_MASTER(0);
            GridData = new List<PropertyMasterViewModels>();
            if (result != null)
            {
                foreach (var item in result)
                {
                    item.Images = allImages?
                        .Where(x => x.PROPERTY_ID == item.PROPERTY_ID)
                        .ToList();

                    GridData.Add(item);
                }
            }
            //if (result != null)
            //{
            //    result = result
            //        .GroupBy(x => x.PROPERTY_ID)
            //        .Select(g => g.First())
            //        .ToList();

            //    foreach (var item in result)
            //    {
            //        item.Images = allImages?
            //            .Where(x => x.PROPERTY_ID == item.PROPERTY_ID)
            //            .ToList();

            //        GridData.Add(item);
            //    }
            //}
            StateHasChanged();
        }


        async Task LoadFilters()
        {
            var data = await PropertyMasterServices.GET_HOSTEL_FILTERS_AND_LIST(
                SelectedGenders.Any() ? string.Join(",", SelectedGenders) : "0",
                SelectedSharing.Any() ? string.Join(",", SelectedSharing) : "0",
                SelectedMinPrice ?? 0,
                SelectedMaxPrice ?? 0
            );

            Model = new HostelFiltersAndListViewModel
            {
                FilterHeaders = data.FilterHeaders,
                GenderFilters = data.GenderFilters,
                SharingFilters = data.SharingFilters,
                PriceFilters = data.PriceFilters
            };

            StateHasChanged();
        }
        MarkupString GetIcon(int type)
        {
            return type switch
            {
                1 => (MarkupString)"<i class='fas fa-venus-mars'></i>",
                2 => (MarkupString)"<i class='fas fa-users'></i>",
                3 => (MarkupString)"<i class='fas fa-tag'></i>",
                _ => (MarkupString)""
            };
        }

        async Task ToggleGender(int value)
        {
            SelectedGenderSingle = value;

            SelectedGenders.Clear();

            if (value != 0)
                SelectedGenders.Add(value);

            await ReloadEverything();
        }
        async Task ToggleSharing(int value)
        {
            SelectedSharingSingle = value;

            SelectedSharing.Clear();

            if (value != 0)
                SelectedSharing.Add(value);

            await ReloadEverything();
        }

        async Task SelectPrice(int min, int? max)
        {
            if (min == 0)
            {
                SelectedMinPrice = null;
                SelectedMaxPrice = null;
            }
            else
            {
                SelectedMinPrice = min;
                SelectedMaxPrice = max;
            }

            await ReloadEverything();
        }
        async Task ReloadEverything()
        {
            await LoadList();
            await LoadFilters();

            StateHasChanged();
        }

        #endregion



        public int card;
        public void OnClickPrev()
        {
            --card;
        }
        public void OnClickNext()
        {
            card++;
        }
    }
}
