using LAMPOSE.ViewModels.CommonViewModels;
using LAMPOSE.ViewModels.FoodViewModels;
using LAMPOSE.ViewModels.StayInViewModels;
using Newtonsoft.Json;
using System.Text;

namespace LAMPOSE.Services.StayInServices
{
    public class StayRatingsServices :IStayRatingsServices
    {
        public LiveUrlViewModel liveUrlViewModel = new LiveUrlViewModel();
        private readonly HttpClient _httpClient;
        public StayRatingsServices(HttpClient httpClient)
        {
            //HttpClientHandler clientHandler = new HttpClientHandler();
            //clientHandler.ServerCertificateCustomValidationCallback += (sender, cert, chain, sslPolicyErrors) => { return true; };
            //clientHandler.SslProtocols = SslProtocols.Tls;
            //HttpClient client = new HttpClient(clientHandler);
            //_httpClient = client;

            _httpClient = httpClient;
        }

        public async Task<bool> ADDUPDATE_REVIEWS(StayRatingsViewModels StayRatingVm)
        {
            try
            {
                var result1 = JsonConvert.SerializeObject(StayRatingVm);
                var content = new StringContent(result1, Encoding.UTF8, "application/json");
                string Url = $"{liveUrlViewModel.LiveURL}/api/StayRatings/ADDUPDATE_REVIEWS";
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

        public async Task<IList<StayRatingsViewModels>> GET_REVIEWS(int PROPERTY_ID)
        {
            try
            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/StayRatings/GET_REVIEWS/{PROPERTY_ID}";

                HttpResponseMessage response = await _httpClient.GetAsync(Url);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<List<StayRatingsViewModels>>(content);
                }

                return null;
            }
            catch
            {
                throw;
            }
        }

        public async Task<StayRatingsViewModels> GET_REVIEWS_BY_ID(int BOOKING_ID)
        {
            try

            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/StayRatings/GET_REVIEWS_BY_ID/{BOOKING_ID}";
                HttpResponseMessage response = await _httpClient.GetAsync(Url);
                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    var info = JsonConvert.DeserializeObject<StayRatingsViewModels>(Content);
                    return (StayRatingsViewModels)await Task.FromResult(info);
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
