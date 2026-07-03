using Blazored.LocalStorage;
using Blazored.Toast.Services;
using LAMPOSE.Services.CommonServices;
using LAMPOSE.Utilities;
using LAMPOSE.ViewModels.CommonViewModels;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace LAMPOSE.Pages.LoginPages
{
    public partial class User_Login
    {
        LoginViewModels loginViewModels = new LoginViewModels();
        [Inject] public ILoginServices LoginServices { get; set; }
        [Inject] public NavigationManager NavigationManager { get; set; }
        [Inject] public IToastService ToastService { get; set; } = default;
        [Inject] public ILocalStorageService localStorage { get; set; }
        [Inject] public IJSRuntime JS { get; set; }
        private bool IsShow { get; set; } = true;
        public int USER_ID { get; set; }
        public bool PageShowDiakogue { get; set; }
        DotNetObjectReference<User_Login> objRef;
        protected override async Task OnInitializedAsync()
        {
            var token = await localStorage.GetItemAsync<string>("Lampose.Stay.Food.User_token");
            //USER_ID = JwtHelper.GetUserId(token);

            if (string.IsNullOrEmpty(token))
            {
                USER_ID = 0;
                PageShowDiakogue = true;

            }
            if (!string.IsNullOrEmpty(token))
            {
                try
                {
                    USER_ID = JwtHelper.GetUserId(token);

                    if (USER_ID != 0)
                    {
                        PageShowDiakogue = false;
                        NavigationManager.NavigateTo("/SelectServices");
                    }
                }
                catch (Exception)
                {
                    USER_ID = 0;
                    PageShowDiakogue = true;
                }
            }
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                await Task.Delay(500);

                // GET CURRENT LOCATION + STORE
                try
                {
                    await JS.InvokeVoidAsync(
                        "getAndStoreCurrentLocation"
                    );
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }

                // SMALL WAIT
                await Task.Delay(2000);

                // READ FROM LOCAL STORAGE
                var lat = await localStorage.GetItemAsync<string>("Lampose_User_Latitude");

                var lng = await localStorage.GetItemAsync<string>("Lampose_User_Longitude");

                Console.WriteLine($"LAT : {lat}");
                Console.WriteLine($"LNG : {lng}");
            }
        }
        //public async Task HandleSubmit()
        //{

        //    var result = await LoginServices.SendOTPAsync(loginViewModels.PhoneNumber);

        //    if (result == null)
        //    {
        //        IsShow = false;
        //    }
        //    else
        //    {

        //        var ParaId = EncodeAndDecode.EncodeTo64(Convert.ToString(loginViewModels.PhoneNumber));
        //        NavigationManager.NavigateTo($"/OTP_login/{ParaId}");

        //    }


        //}

        public async Task HandleSubmit()
        {

            var result = await LoginServices.SendOTPAsync(loginViewModels.PhoneNumber);

            if (result == null || result == "FAILED" || result.StartsWith("ERROR"))
            {
                IsShow = false;
                ToastService.ShowError("Failed to send OTP");
            }
            else
            {
                // Show OTP in toast message
                ToastService.ShowSuccess($"OTP sent successfully: {result}");

                var ParaId = EncodeAndDecode.EncodeTo64(Convert.ToString(loginViewModels.PhoneNumber));
                NavigationManager.NavigateTo($"/OTP_login/{ParaId}");
            }


        }

    }
}
