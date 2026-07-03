using LAMPOSE.ViewModels.CommonViewModels;
using LAMPOSE.ViewModels.FoodViewModels;
using Newtonsoft.Json;
using System.Net.Http;
using System.Net.Http.Json;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace LAMPOSE.Services.FoodServices
{
    public class MessSubServices : IMessSubServices
    {
        public LiveUrlViewModel liveUrlViewModel = new LiveUrlViewModel();
        private readonly HttpClient _httpClient;
        public MessSubServices(HttpClient httpClient)
        {
            //HttpClientHandler clientHandler = new HttpClientHandler();
            //clientHandler.ServerCertificateCustomValidationCallback += (sender, cert, chain, sslPolicyErrors) => { return true; };
            //clientHandler.SslProtocols = SslProtocols.Tls;
            //HttpClient client = new HttpClient(clientHandler);
            //_httpClient = client;

            _httpClient = httpClient;
        }
        public async Task<IList<MessSubViewModels>> Get_SubscriptionPlans(int RESTAURANT_ID)
        {
            try
            {
                string Url =
                    $"{liveUrlViewModel.LiveURL}/api/MessSub/Get_SubscriptionPlans/{RESTAURANT_ID}";

                HttpResponseMessage response = await _httpClient.GetAsync(Url);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<List<MessSubViewModels>>(content);
                }

                return null;
            }
            catch
            {
                throw;
            }
        }
        public async Task<int> UserSubscription(UserSubcriptionViewModels userSubVm)
        {
            string url = $"{liveUrlViewModel.LiveURL}/api/MessSub/UserSubscription";

            var response = await _httpClient.PostAsJsonAsync(url, userSubVm);
            var error = await response.Content.ReadAsStringAsync();
            Console.WriteLine(error);   // Put a breakpoint here
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<int>();
            }

            return 0;
        }

        public async Task<UserSubcriptionViewModels> UserSubscriptionById(int SUBSCRIPTION_ID)
        {
            try
            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/MessSub/UserSubscriptionById/{SUBSCRIPTION_ID}";
                HttpResponseMessage response = await _httpClient.GetAsync(Url);

                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<UserSubcriptionViewModels>(Content);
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
