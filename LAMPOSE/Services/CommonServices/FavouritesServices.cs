using LAMPOSE.ViewModels.CommonViewModels;
using LAMPOSE.ViewModels.StayInViewModels;
using Newtonsoft.Json;
using System.Net.Http.Json;
using System.Text;

namespace LAMPOSE.Services.CommonServices
{
    public class FavouritesServices : IFavouritesServices
    {
        public LiveUrlViewModel liveUrlViewModel = new LiveUrlViewModel();
        private readonly HttpClient _httpClient;
        public FavouritesServices(HttpClient httpClient)
        {
            //HttpClientHandler clientHandler = new HttpClientHandler();
            //clientHandler.ServerCertificateCustomValidationCallback += (sender, cert, chain, sslPolicyErrors) => { return true; };
            //clientHandler.SslProtocols = SslProtocols.Tls;
            //HttpClient client = new HttpClient(clientHandler);
            //_httpClient = client;

            _httpClient = httpClient;
        }
     
        public async Task<bool> ADDUPDATE_Favourites(FavouritesViewModels favouritevm)
        {
            try
            {
                var result1 = JsonConvert.SerializeObject(favouritevm);
                var content = new StringContent(result1, Encoding.UTF8, "application/json");
                //var List<UnitMasterViewModels>info = JsonConvert.DeserializeObject<List<UnitMasterViewModels>>(Content);
                string Url = $"{liveUrlViewModel.LiveURL}/api/Favourite/ADDUPDATE_Favourites";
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

        public async Task<FavouritesViewModels> FAVOURITE_BY_ID(int Favourites_id)
        {
            try
            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/Favourite/FAVOURITE_BY_ID/{Favourites_id}";
                HttpResponseMessage response = await _httpClient.GetAsync(Url);

                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<FavouritesViewModels>(Content);
                }
                return null;
            }
            catch
            {
                throw;
            }
        }

        public async Task<IList<FavouritesViewModels>> GETLIST_Favourites(int USER_ID, int MODULE_ID, int Reference_id, int Reference_type_id)
        {
           try
            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/Favourite/GETLIST_Favourites/{USER_ID}/{MODULE_ID}/{Reference_id}/{Reference_type_id}";

                HttpResponseMessage response = await _httpClient.GetAsync(Url);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    var info = JsonConvert.DeserializeObject<List<FavouritesViewModels>>(content);
                    return info;   // no need for Task.FromResult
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
