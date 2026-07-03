using LAMPOSE.ViewModels.CommonViewModels;
using LAMPOSE.ViewModels.FoodViewModels;
using Newtonsoft.Json;

namespace LAMPOSE.Services.FoodServices
{
    public class FilterServices : IFilterServices
    {
        public LiveUrlViewModel liveUrlViewModel = new LiveUrlViewModel();
        private readonly HttpClient _httpClient;
        public FilterServices(HttpClient httpClient)
        {
            //HttpClientHandler clientHandler = new HttpClientHandler();
            //clientHandler.ServerCertificateCustomValidationCallback += (sender, cert, chain, sslPolicyErrors) => { return true; };
            //clientHandler.SslProtocols = SslProtocols.Tls;
            //HttpClient client = new HttpClient(clientHandler);
            //_httpClient = client;

            _httpClient = httpClient;
        }

        public async Task<IList<FilterMasterViewModel>> GET_FILTER_MASTER()
        {
            try
            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/Filter/GET_FILTER_MASTER";

                HttpResponseMessage response = await _httpClient.GetAsync(Url);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<List<FilterMasterViewModel>>(content);
                }

                return null;
            }
            catch
            {
                throw;
            }
        }

        public async Task<IList<FilterItemsViewModel>> GET_FILTER_ITEMS(int FILTER_MASTER_ID)
        {
            try
            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/Filter/GET_FILTER_ITEMS/{FILTER_MASTER_ID}";

                HttpResponseMessage response = await _httpClient.GetAsync(Url);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<List<FilterItemsViewModel>>(content);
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
