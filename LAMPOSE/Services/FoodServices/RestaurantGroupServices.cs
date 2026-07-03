using LAMPOSE.ViewModels.CommonViewModels;
using LAMPOSE.ViewModels.FoodViewModels;
using LAMPOSE.ViewModels.StayInViewModels;
using Newtonsoft.Json;
using System.Data;
using System.Net.Http.Json;

namespace LAMPOSE.Services.FoodServices
{
    public class RestaurantGroupServices : IRestaurantGroupServices
    {
        public LiveUrlViewModel liveUrlViewModel = new LiveUrlViewModel();
        private readonly HttpClient _httpClient;
        public RestaurantGroupServices(HttpClient httpClient)
        {
            //HttpClientHandler clientHandler = new HttpClientHandler();
            //clientHandler.ServerCertificateCustomValidationCallback += (sender, cert, chain, sslPolicyErrors) => { return true; };
            //clientHandler.SslProtocols = SslProtocols.Tls;
            //HttpClient client = new HttpClient(clientHandler);
            //_httpClient = client;

            _httpClient = httpClient;
        }
        public async Task<bool> ADDUPDATEFDP_RESTAURANT(RestaurantGroupViewModels RestaurantVm, DataTable objResstaurantMasterViewModel)
        {
            try
            {

                string[] paramList = new string[2];
                paramList[0] = JsonConvert.SerializeObject(RestaurantVm);
                paramList[1] = JsonConvert.SerializeObject(objResstaurantMasterViewModel);

                string url = $"{liveUrlViewModel.LiveURL}/api/RestaurantGroup/ADDUPDATEFDP_RESTAURANT";
                var response = await _httpClient.PostAsJsonAsync(url, paramList);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return Convert.ToBoolean(content);
                }

                return false;
            }
            catch
            {
                throw;
            }
        }

        public async Task<RestaurantGroupViewModels> GET_RESTAURANTBYID(int USER_ID)
        {
            try
            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/RestaurantGroup/GET_RESTAURANTBYID/{USER_ID}";
                HttpResponseMessage response = await _httpClient.PostAsync(Url, null);

                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<RestaurantGroupViewModels>(Content);
                }
                return null;
            }
            catch
            {
                throw;
            }
        }
    }
}
