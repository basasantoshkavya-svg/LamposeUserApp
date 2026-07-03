using Blazored.LocalStorage;
using LAMPOSE.Services.CommonServices;
using LAMPOSE.Services.StayInServices;
using LAMPOSE.Utilities;
using LAMPOSE.ViewModels.CommonViewModels;
using LAMPOSE.ViewModels.StayInViewModels;
using Microsoft.AspNetCore.Components;

namespace LAMPOSE.Pages.Stay
{
    public partial class WishList
    {
        FavouritesViewModels favouritevm = new FavouritesViewModels();
        PropertyMasterViewModels PropertyMasterVM = new PropertyMasterViewModels();
        [Parameter] public string PTypeId { get; set; }
        [Inject] IPropertyMasterServices PropertyMasterServices { get; set; }
        public List<ImageMasterViewModels> Images { get; set; }
        public List<FavouritesViewModels> GridData = new List<FavouritesViewModels>();
        [Inject] IImageMasterServices ImageMasterServices { get; set; }


        [Inject] public NavigationManager NavigationManager { get; set; }

        [Inject] IFavouritesServices FavouritesServices { get; set; }
        [Inject] public ILocalStorageService localStorage { get; set; }

        public int User_Id;
        public int MODULE_ID = 1;      
        public int Reference_id = 0;       
        public int Reference_type_id = 0;
        public int PropertyTypeId { get; set; }
        protected override async Task OnInitializedAsync()
        {
            var token = await localStorage.GetItemAsync<string>("Lampose.Stay.Food.User_token");
            User_Id = JwtHelper.GetUserId(token);
            PropertyTypeId = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(PTypeId));
            await FavouritesList(User_Id, MODULE_ID, Reference_id, PropertyTypeId);
           
        }


        //public async Task FavouritesList(int user_id, int MODULE_ID, int Reference_id, int Reference_type_id)
        //    {
        //        GridData = new List<FavouritesViewModels>();
        //        var result = await FavouritesServices.GETLIST_Favourites(user_id, MODULE_ID, Reference_id, Reference_type_id);
        //        if (result != null)
        //        {
        //            foreach (var item in result)
        //            {

        //                GridData.Add(new FavouritesViewModels()
        //                {

        //                    Favourites_id=item.Favourites_id,
        //                    user_id = item.user_id,                                                             
        //                    module_id = item.module_id,
        //                    Reference_id = item.Reference_id,
        //                    Reference_type_id = item.Reference_type_id,
        //                    PROPERTY_NAME = item.PROPERTY_NAME,
        //                    ADDRESS = item.ADDRESS,
        //                    MIN_PRICE = item.MIN_PRICE,
        //                    AVERAGE_RATING = item.AVERAGE_RATING,
        //                    STATUS = item.STATUS,

        //                });
        //            }

        //        }
        //        StateHasChanged();
        //    }

        public async Task FavouritesList(int user_id, int MODULE_ID, int Reference_id, int Reference_type_id)
        {
            GridData = new List<FavouritesViewModels>();

            // Step 1: Get favourites
            var result = await FavouritesServices.GETLIST_Favourites(user_id, MODULE_ID, Reference_id, Reference_type_id);

            // Step 2: Get ALL property images (same as PropertyMaster)
            var allImages = await ImageMasterServices.GETLIST_IMAGES_MASTER(0);

            if (result != null)
            {
                foreach (var item in result)
                {
                    var favItem = new FavouritesViewModels()
                    {
                        Favourites_id = item.Favourites_id,
                        user_id = item.user_id,
                        module_id = item.module_id,
                        Reference_id = item.Reference_id,
                        Reference_type_id = item.Reference_type_id,
                        PROPERTY_NAME = item.PROPERTY_NAME,
                        ADDRESS = item.ADDRESS,
                        MIN_PRICE = item.MIN_PRICE,
                        AVERAGE_RATING = item.AVERAGE_RATING,
                        STATUS = item.STATUS
                    };

                    // ✅ Step 3: Attach images (IMPORTANT)
                    if (allImages != null)
                    {
                        favItem.Images = allImages
                            .Where(x => x.PROPERTY_ID == item.Reference_id)
                            .ToList();
                    }

                    GridData.Add(favItem);
                }
            }

            StateHasChanged();
        }

        //private async Task ToggleFavourite(FavouritesViewModels item)
        //{
        //    var favourite = new FavouritesViewModels
        //    {
        //        Favourites_id = item.Favourites_id,
        //        user_id = User_Id,
        //        module_id = 1, // module id 1 mean sit is stayin ,id stored in AD_MF_MASTER table                        
        //        Reference_id = item.Reference_id,
        //        Reference_type_id = item.Reference_type_id,
        //        STATUS = 0,
        //    };

        //    var result = await FavouritesServices.ADDUPDATE_Favourites(favourite);
        //    if (result != null)
        //    {
        //        // Remove item immediately from UI
        //        GridData.Remove(item);
        //        StateHasChanged();
        //    }

        //}


        private async Task ToggleFavourite(FavouritesViewModels item)
        {
            //var result = await PropertyMasterServices.GetProperty_MasterById(item.Reference_id);
            //if (result != null)
            //{
            //    PropertyMasterVM = result;

            //}
            item.STATUS = item.STATUS == 0 ? 1 : 0;
           
            var result1 = await FavouritesServices.ADDUPDATE_Favourites(item);
            
        }


        public async Task GetProperty_MasterById(int PROPERTY_ID)
        {
            var result = await PropertyMasterServices.GetProperty_MasterById(PROPERTY_ID);
            if (result != null)
            {
                PropertyMasterVM = result;

            }
            StateHasChanged();
        }
        public void Back()
        {
            var PTypeId = EncodeAndDecode.EncodeTo64(Convert.ToString(PropertyTypeId));
            NavigationManager.NavigateTo($"/Stay/Stay_Hotels/{PTypeId}");
        }


    }
}
