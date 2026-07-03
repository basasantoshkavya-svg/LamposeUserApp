using LAMPOSE.ViewModels.CommonViewModels;
using LAMPOSE.ViewModels.FoodViewModels;
using Newtonsoft.Json;
using System.Data;

namespace LAMPOSE.Services.FoodServices
{
    public class RestaurantItemsServices : IRestaurantItemsServices
    {
        public LiveUrlViewModel liveUrlViewModel = new LiveUrlViewModel();
        private readonly HttpClient _httpClient;
        public RestaurantItemsServices(HttpClient httpClient)
        {
            //HttpClientHandler clientHandler = new HttpClientHandler();
            //clientHandler.ServerCertificateCustomValidationCallback += (sender, cert, chain, sslPolicyErrors) => { return true; };
            //clientHandler.SslProtocols = SslProtocols.Tls;
            //HttpClient client = new HttpClient(clientHandler);
            //_httpClient = client;

            _httpClient = httpClient;
        }




        public async Task<RestaurantItemsViewModels> GET_RESTAURANT_ITEM_BYID(int MENU_ITEM_ID)
        {

            try

            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/RestaurantItems/GET_RESTAURANT_ITEM_BYID/{MENU_ITEM_ID}";
                HttpResponseMessage response = await _httpClient.GetAsync(Url);
                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    var info = JsonConvert.DeserializeObject<RestaurantItemsViewModels>(Content);
                    return (RestaurantItemsViewModels)await Task.FromResult(info);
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

        public async Task<List<RestaurantItemsViewModels>>GETLIST_RESTAURANT_MENU_ITEM(int RESTAURANT_ID, int USER_ID,string searchText = "0",int FOOD_TYPE_ID = 0)
        {
            try
            {
                string Url =
                $"{liveUrlViewModel.LiveURL}/api/RestaurantItems/" +
                $"GETLIST_RESTAURANT_MENU_ITEM/" +
                $"{RESTAURANT_ID}/" +
                $"{USER_ID}/" +
                $"{searchText}/" +
                $"{FOOD_TYPE_ID}";

                HttpResponseMessage response =
                await _httpClient.GetAsync(Url);

                if (response.IsSuccessStatusCode)
                {
                    var content =
                    await response.Content.ReadAsStringAsync();

                    return JsonConvert.DeserializeObject
                    <
                        List<RestaurantItemsViewModels>
                    >(content);
                }

                return null;
            }
            catch
            {
                throw;
            }
        }

        //public async Task<List<RestaurantItemsViewModels>> GETLIST_RESTAURANT_MENU_ITEM(int RESTAURANT_ID, int USER_ID, string searchText="0")
        //{
        //    try
        //    {
        //        string Url = $"{liveUrlViewModel.LiveURL}/api/RestaurantItems/GETLIST_RESTAURANT_MENU_ITEM/{RESTAURANT_ID}/{USER_ID}/{searchText}";

        //        HttpResponseMessage response = await _httpClient.GetAsync(Url);

        //        if (response.IsSuccessStatusCode)
        //        {
        //            var content = await response.Content.ReadAsStringAsync();
        //            return JsonConvert.DeserializeObject<List<RestaurantItemsViewModels>>(content);
        //        }

        //        return null;
        //    }
        //    catch
        //    {
        //        throw;
        //    }
        //}


        public async Task<List<RestaurantItemsViewModels>>
GET_SUGGESTION_ITEMS
(
    int RESTAURANT_ID,
    int USER_ID,
    int FOOD_TYPE_ID
)
        {
            try
            {
                string Url =
                $"{liveUrlViewModel.LiveURL}/api/RestaurantItems/" +
                $"GET_SUGGESTION_ITEMS/" +
                $"{RESTAURANT_ID}/" +
                $"{USER_ID}/" +
                $"{FOOD_TYPE_ID}";

                HttpResponseMessage response =
                await _httpClient.GetAsync(Url);

                if (response.IsSuccessStatusCode)
                {
                    var content =
                    await response.Content.ReadAsStringAsync();

                    return JsonConvert.DeserializeObject
                    <
                        List<RestaurantItemsViewModels>
                    >(content);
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