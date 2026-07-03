using LAMPOSE.ViewModels.CommonViewModels;
using LAMPOSE.ViewModels.FoodViewModels;
using Newtonsoft.Json;

namespace LAMPOSE.Services.FoodServices
{
    public class UserCategoryMasterServices : IUserCategoryMasterServices
    {
        public LiveUrlViewModel liveUrlViewModel = new LiveUrlViewModel();
        private readonly HttpClient _httpClient;
        public UserCategoryMasterServices(HttpClient httpClient)
        {
            //HttpClientHandler clientHandler = new HttpClientHandler();
            //clientHandler.ServerCertificateCustomValidationCallback += (sender, cert, chain, sslPolicyErrors) => { return true; };
            //clientHandler.SslProtocols = SslProtocols.Tls;
            //HttpClient client = new HttpClient(clientHandler);
            //_httpClient = client;

            _httpClient = httpClient;
        }
        public async Task<IList<UserCategoryMasterViewModels>> GetListOf_Ad_FD_CATEGORY_MASTER()
        {
            try
            {
                string Url =
                    $"{liveUrlViewModel.LiveURL}/api/UserCategoryMaster/GetListOf_Ad_FD_CATEGORY_MASTER";

                HttpResponseMessage response = await _httpClient.GetAsync(Url);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<List<UserCategoryMasterViewModels>>(content);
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
