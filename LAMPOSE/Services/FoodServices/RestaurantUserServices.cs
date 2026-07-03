using LAMPOSE.ViewModels.CommonViewModels;
using LAMPOSE.ViewModels.FoodViewModels;
using LAMPOSE.ViewModels.StayInViewModels;
using Newtonsoft.Json;

namespace LAMPOSE.Services.FoodServices
{
    public class RestaurantUserServices : IRestaurantUserServices
    {
        public LiveUrlViewModel liveUrlViewModel = new LiveUrlViewModel();
        private readonly HttpClient _httpClient;
        public RestaurantUserServices(HttpClient httpClient)
        {
            //HttpClientHandler clientHandler = new HttpClientHandler();
            //clientHandler.ServerCertificateCustomValidationCallback += (sender, cert, chain, sslPolicyErrors) => { return true; };
            //clientHandler.SslProtocols = SslProtocols.Tls;
            //HttpClient client = new HttpClient(clientHandler);
            //_httpClient = client;

            _httpClient = httpClient;
        }
        //public async Task<IList<RestaurantUserViewModels>> GETLIST_RESTAURANTMaster()
        //{
        //    try
        //    {
        //        string Url = $"{liveUrlViewModel.LiveURL}/api/RestaurantUser/GETLISTRESTAURANTMaster";
        //        HttpResponseMessage response = await _httpClient.GetAsync(Url);

        //        if (response.IsSuccessStatusCode)
        //        {
        //            var Content = await response.Content.ReadAsStringAsync();
        //            return JsonConvert.DeserializeObject<IList<RestaurantUserViewModels>>(Content);
        //        }
        //        return null;
        //    }
        //    catch
        //    {
        //        throw;
        //    }
        //}

        //public async Task<IList<RestaurantUserViewModels>> GETLIST_RESTAURANTMaster(int RESTAURANT_TYPE_ID, int UNIT_ID)
        //{
        //    try
        //    {
        //        string Url = $"{liveUrlViewModel.LiveURL}/api/RestaurantUser/GETLISTRESTAURANTMaster/{RESTAURANT_TYPE_ID}/{UNIT_ID}";

        //        HttpResponseMessage response = await _httpClient.GetAsync(Url);

        //        if (response.IsSuccessStatusCode)
        //        {
        //            var content = await response.Content.ReadAsStringAsync();
        //            var info = JsonConvert.DeserializeObject<List<RestaurantUserViewModels>>(content);
        //            return info;

        //        }
        //        else
        //        {
        //            return null;
        //        }
        //    }
        //    catch
        //    {
        //        throw;
        //    }
        //}
        public async Task<IList<RestaurantUserViewModels>> GETLIST_RESTAURANTMaster(int USER_ID)
        {
            try
            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/RestaurantUser/GETLIST_RESTAURANTMaster/{USER_ID}";

                HttpResponseMessage response = await _httpClient.GetAsync(Url);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<List<RestaurantUserViewModels>>(content);
                }

                return null;
            }
            catch
            {
                throw;
            }
        }
        public async Task<IList<RestaurantUserViewModels>> GetListBy_TypeId_Restaurentmaster(int RESTAURANT_TYPE_ID, string SearchText )
        {
            try
            {
                SearchText = string.IsNullOrWhiteSpace(SearchText)   ? "0" : SearchText;

                string Url = $"{liveUrlViewModel.LiveURL}/api/RestaurantUser/GetListBy_TypeId_Restaurentmaster/{RESTAURANT_TYPE_ID}/{SearchText}";

                HttpResponseMessage response = await _httpClient.GetAsync(Url);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<List<RestaurantUserViewModels>>(content);
                }

                return null;
            }
            catch
            {
                throw;
            }
        }

        public async Task<IList<RestaurantUserViewModels>> GET_RESTAURANT_Master_BYID(int USER_ID, int RESTAURANT_TYPE_ID)
        {
            try
            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/RestaurantUser/GET_RESTAURANT_Master_BYID/{USER_ID}/{RESTAURANT_TYPE_ID}";

                HttpResponseMessage response = await _httpClient.GetAsync(Url);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<List<RestaurantUserViewModels>>(content);
                }

                return null;
            }
            catch
            {
                throw;
            }
        }

        public async Task<RestaurantUserViewModels> Restaurant_ByID(int RESTAURANT_ID)
        {
            try

            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/RestaurantUser/Restaurant_ByID/{RESTAURANT_ID}";
                HttpResponseMessage response = await _httpClient.GetAsync(Url);
                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    var info = JsonConvert.DeserializeObject<RestaurantUserViewModels>(Content);
                    return (RestaurantUserViewModels)await Task.FromResult(info);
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


        public async Task<IList<RestaurantUserViewModels>>
Get_FILTER_LIST_Restaurentmaster(
int RESTAURANT_TYPE_ID,
string SearchText,
int CATEGORY_ID,
string FILTER_VALUE,
decimal LATITUDE,
decimal LONGITUDE,
int PAGE_NUMBER,
int PAGE_SIZE)
        {
            try
            {
                string Url =
                $"{liveUrlViewModel.LiveURL}/api/RestaurantUser/Get_FILTER_LIST_Restaurentmaster/" +
                $"{RESTAURANT_TYPE_ID}/" +
                $"{(string.IsNullOrWhiteSpace(SearchText) ? "0" : SearchText)}/" +
                $"{CATEGORY_ID}/" +
                $"{(string.IsNullOrWhiteSpace(FILTER_VALUE) ? "0" : FILTER_VALUE)}/" +
                $"{LATITUDE}/" +
                $"{LONGITUDE}/" +
                $"{PAGE_NUMBER}/" +
                $"{PAGE_SIZE}";

                HttpResponseMessage response =
                await _httpClient.GetAsync(Url);

                if (response.IsSuccessStatusCode)
                {
                    var content =
                    await response.Content.ReadAsStringAsync();

                    return JsonConvert.DeserializeObject
                    <List<RestaurantUserViewModels>>(content);
                }

                return null;
            }
            catch
            {
                throw;
            }
        }



        //        public async Task<IList<RestaurantUserViewModels>> Get_FILTER_LIST_Restaurentmaster(
        //int RESTAURANT_TYPE_ID,
        //string SearchText,
        //int CATEGORY_ID,
        //string FILTER_VALUE,
        //decimal LATITUDE,
        //decimal LONGITUDE,
        //int PAGE_NUMBER,
        //int PAGE_SIZE)
        //        {
        //            try
        //            {
        //                string Url =
        //                $"{liveUrlViewModel.LiveURL}/api/RestaurantUser/GetListBy_TypeId_Restaurentmaster/" +
        //                $"{RESTAURANT_TYPE_ID}/" +
        //                $"{SearchText}/" +
        //                $"{CATEGORY_ID}/" +
        //                $"{FILTER_VALUE}/" +
        //                $"{LATITUDE}/" +
        //                $"{LONGITUDE}/" +
        //                $"{PAGE_NUMBER}/" +
        //                $"{PAGE_SIZE}";

        //                HttpResponseMessage response = await _httpClient.GetAsync(Url);

        //                if (response.IsSuccessStatusCode)
        //                {
        //                    var content = await response.Content.ReadAsStringAsync();

        //                    return JsonConvert.DeserializeObject<List<RestaurantUserViewModels>>(content);
        //                }

        //                return null;
        //            }
        //            catch
        //            {
        //                throw;
        //            }
        //        }

    }
}
