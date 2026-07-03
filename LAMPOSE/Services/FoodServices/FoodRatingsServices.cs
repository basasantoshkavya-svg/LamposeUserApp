using LAMPOSE.ViewModels.CommonViewModels;
using LAMPOSE.ViewModels.FoodViewModels;
using Newtonsoft.Json;
using System.Text;

namespace LAMPOSE.Services.FoodServices
{
    public class FoodRatingsServices : IFoodRatingsServices
    {
        public LiveUrlViewModel liveUrlViewModel = new LiveUrlViewModel();
        private readonly HttpClient _httpClient;
        public FoodRatingsServices(HttpClient httpClient)
        {
            //HttpClientHandler clientHandler = new HttpClientHandler();
            //clientHandler.ServerCertificateCustomValidationCallback += (sender, cert, chain, sslPolicyErrors) => { return true; };
            //clientHandler.SslProtocols = SslProtocols.Tls;
            //HttpClient client = new HttpClient(clientHandler);
            //_httpClient = client;

            _httpClient = httpClient;
        }
        public async Task<bool> ADDUPDATE_FD_REVIEWS(FoodRatingsViewModels FoodRatingVm)
        {
            try
            {
                var result1 = JsonConvert.SerializeObject(FoodRatingVm);
                var content = new StringContent(result1, Encoding.UTF8, "application/json");
                string Url = $"{liveUrlViewModel.LiveURL}/api/FoodRatings/ADDUPDATE_FD_REVIEWS";
                // client.BaseAddress = new Uri(Url);
                HttpResponseMessage response = await _httpClient.PostAsync(Url, content);
                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();

                    return await Task.FromResult(Convert.ToBoolean(Content));
                }
                else
                {
                    return false;
                }
            }
            catch
            {
                throw;
            }
        }

        public async Task<IList<FoodRatingsViewModels>> GET_FD_REVIEWS(int RESTAURANT_ID)
        {
            try
            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/FoodRatings/GET_FD_REVIEWS/{RESTAURANT_ID}";

                HttpResponseMessage response = await _httpClient.GetAsync(Url);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<List<FoodRatingsViewModels>>(content);
                }

                return null;
            }
            catch
            {
                throw;
            }
        }

        public async Task<FoodRatingsViewModels> GET_FD_REVIEW_BY_ID(int REVIEW_ID)
        {
            try

            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/FoodRatings/GET_FD_REVIEW_BY_ID/{REVIEW_ID}";
                HttpResponseMessage response = await _httpClient.GetAsync(Url);
                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    var info = JsonConvert.DeserializeObject<FoodRatingsViewModels>(Content);
                    return (FoodRatingsViewModels)await Task.FromResult(info);
                }
                else
                {
                    return null;
                }
            }
            catch
            {
                throw;
            }
        }

        public async Task<FoodRatingsViewModels> GET_REVIEW_BY_Order_ID(int ORDER_ID)
        {
            try

            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/FoodRatings/GET_REVIEW_BY_Order_ID/{ORDER_ID}";
                HttpResponseMessage response = await _httpClient.GetAsync(Url);
                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    var info = JsonConvert.DeserializeObject<FoodRatingsViewModels>(Content);
                    return (FoodRatingsViewModels)await Task.FromResult(info);
                }
                else
                {
                    return null;
                }
            }
            catch
            {
                throw;
            }
        }
    }
}
