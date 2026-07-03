using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components;

namespace LAMPOSE.Pages.LoginPages
{
    public partial class Lampose
    {
        [Inject] public NavigationManager NavigationManager { get; set; }
        [Inject] ILocalStorageService localStorage { get; set; }
        public int USER_ID { get; set; }
        protected override async Task OnInitializedAsync()
        {
            await Task.Delay(2000);
            var token = await localStorage.GetItemAsync<string>("Lampose.Stay.Food.User_token");


            if (string.IsNullOrEmpty(token))
            {
                NavigationManager.NavigateTo("/User_Login");
                return;
            }
            USER_ID = JwtHelper.GetUserId(token);
            if (USER_ID == 0)
            {
                NavigationManager.NavigateTo("/User_Login");
                return;
            }
            else
            {
                NavigationManager.NavigateTo("/SelectServices");
                return;
            }
                
        }
    }
}
