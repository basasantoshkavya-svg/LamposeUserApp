using Blazored.LocalStorage;
using LAMPOSE.Services.FoodServices;
using LAMPOSE.Utilities;
using LAMPOSE.ViewModels.FoodViewModels;
using Microsoft.AspNetCore.Components;

namespace LAMPOSE.Pages.Food_Module.MESS
{
    public partial class SubscriptionConfrimed
    {
        UserSubcriptionViewModels SubcriptionVm = new UserSubcriptionViewModels();

        [Inject] public NavigationManager NavigationManager { get; set; }
        [Inject] IMessSubServices MessSubServices { get; set; }
        [Inject] ILocalStorageService localStorage { get; set; }


        [Parameter] public string ParaId2 { get; set; }
        public int SubscriptionId { get; set; }
        public int User_Id { get; set; }

        protected override async Task OnInitializedAsync()
        {
            var token = await localStorage.GetItemAsync<string>("Lampose.Stay.Food.User_token");
            User_Id = JwtHelper.GetUserId(token);
            SubscriptionId = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(ParaId2));
            await UserSubById(SubscriptionId);

        }

        public async Task UserSubById(int SUBSCRIPTION_ID)
        {
            var result = await MessSubServices.UserSubscriptionById(SUBSCRIPTION_ID);
            if (result != null)
            {
                SubcriptionVm = result;
            }

            StateHasChanged();
        }

        public void FoodDashboard()
        {

            NavigationManager.NavigateTo("/FoodDashboard}");

        }
    }
}
