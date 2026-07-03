using LAMPOSE.ViewModels.CommonViewModels;
using LAMPOSE.ViewModels.FoodViewModels;
using Newtonsoft.Json;
using System.Net.Http;

namespace LAMPOSE.Services.FoodServices
{
    public class RestaurantTypeMasterServices : IRestaurantTypeMasterServices
    {
        public LiveUrlViewModel liveUrlViewModel = new LiveUrlViewModel();
        private readonly HttpClient _httpClient;
        public RestaurantTypeMasterServices(HttpClient httpClient)
        {
            //HttpClientHandler clientHandler = new HttpClientHandler();
            //clientHandler.ServerCertificateCustomValidationCallback += (sender, cert, chain, sslPolicyErrors) => { return true; };
            //clientHandler.SslProtocols = SslProtocols.Tls;
            //HttpClient client = new HttpClient(clientHandler);
            //_httpClient = client;

            _httpClient = httpClient;
        }
        public async Task<IList<RestaurantTypeMasterViewModels>> GETLIST_RESTAURANT_TYPE()
        {
            try
            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/RestaurantTypeMaster/GETLIST_RESTAURANT_TYPE";
                HttpResponseMessage response = await _httpClient.GetAsync(Url);

                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<IList<RestaurantTypeMasterViewModels>>(Content);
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
