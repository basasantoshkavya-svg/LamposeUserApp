using LAMPOSE.ViewModels.CommonViewModels;
using LAMPOSE.ViewModels.FoodViewModels;
using LAMPOSE.ViewModels.StayInViewModels;
using Newtonsoft.Json;
using System.Data;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;

namespace LAMPOSE.Services.FoodServices
{
    public class CartMasterViewServices : ICartMasterViewServices
    {
        public LiveUrlViewModel liveUrlViewModel = new LiveUrlViewModel();
        private readonly HttpClient _httpClient;
        public CartMasterViewServices(HttpClient httpClient)
        {
            //HttpClientHandler clientHandler = new HttpClientHandler();
            //clientHandler.ServerCertificateCustomValidationCallback += (sender, cert, chain, sslPolicyErrors) => { return true; };
            //clientHandler.SslProtocols = SslProtocols.Tls;
            //HttpClient client = new HttpClient(clientHandler);
            //_httpClient = client;

            _httpClient = httpClient;
        }



        public async Task<IList<CartItemsViewModels>> GetCartDetails(int User_Id)
        {
            try
            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/CartMaster/GetCartDetails/{User_Id}";

                HttpResponseMessage response = await _httpClient.GetAsync(Url);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    var info = JsonConvert.DeserializeObject<List<CartItemsViewModels>>(content);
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

        public async Task<bool> AddUpdateCart(CartMasterViewModels CartVm,List<objCartItemsViewModels> objCartItemsViewModels)
        {
            string[] para = new string[2];
            try
            {
                

                // paramList[0] → CartMaster JSON
                para[0] = JsonConvert.SerializeObject(CartVm);

                // paramList[1] → CartItems JSON
                para[1] = JsonConvert.SerializeObject(objCartItemsViewModels);

                string url = $"{liveUrlViewModel.LiveURL}/api/CartMaster/AddUpdateCart";

                var apiResponse = await _httpClient.PostAsJsonAsync(url, para);

                if (apiResponse.IsSuccessStatusCode)
                {
                    var content = await apiResponse.Content.ReadAsStringAsync();
                    return await Task.FromResult(Convert.ToBoolean(content));
                    //return Convert.ToBoolean(content);
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                // log ex.Message if needed
                throw;
            }
        }

        public async Task<bool> UPDATE_FD_CART_ITEMS(CartItemsViewModels CartItems)
        {
            try
            {
                string url =
                    $"{liveUrlViewModel.LiveURL}/api/CartMaster/UPDATE_FD_CART_ITEMS";

                var json = JsonConvert.SerializeObject(CartItems);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await _httpClient.PostAsync(url, content);

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<bool>(result);
                }

                return false;
            }
            catch
            {
                throw;
            }
        }

        public async Task<IList<CartItemsViewModels>> GetCART_ITEMSById(int User_Id)
        {
            try
            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/CartMaster/GetCART_ITEMSById/{User_Id}";

                HttpResponseMessage response = await _httpClient.GetAsync(Url);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    var info = JsonConvert.DeserializeObject<List<CartItemsViewModels>>(content);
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

        public async Task<IList<CartItemsViewModels>> GetCART_Master_ById(int User_Id)
        {
            try
            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/CartMaster/GetCART_ITEMSById/{User_Id}";

                HttpResponseMessage response = await _httpClient.GetAsync(Url);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    var info = JsonConvert.DeserializeObject<List<CartItemsViewModels>>(content);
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

        public async Task<bool> ClearCart(int CART_ID, int USER_ID)
        {
            try
            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/CartMaster/ClearCart/{CART_ID}/{USER_ID}";
                HttpResponseMessage response = await _httpClient.GetAsync(Url);
                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    return Convert.ToBoolean(Content);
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

       
    }
}

