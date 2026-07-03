using LAMPOSE.ViewModels.CommonViewModels;
using LAMPOSE.ViewModels.FoodViewModels;
using Newtonsoft.Json;
using System.Data;
using System.Net.Http.Json;
using System.Text;

namespace LAMPOSE.Services.CommonServices
{
    public class UserAddressServices : IUserAddressServices
    {
        public LiveUrlViewModel liveUrlViewModel = new LiveUrlViewModel();
        private readonly HttpClient _httpClient;

        public UserAddressServices(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<bool> ADDUPDATE_UserAddress(UserAddressViewModel User)
        {
            try
            {
                var result1 = JsonConvert.SerializeObject(User);
                var content = new StringContent(result1, Encoding.UTF8, "application/json");
                //var List<UnitMasterViewModels>info = JsonConvert.DeserializeObject<List<UnitMasterViewModels>>(Content);
                string Url = $"{liveUrlViewModel.LiveURL}/api/UserAddress/ADDUPDATE_UserAddress";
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



        public async Task<UserAddressViewModel> GetUserAddress_ById(int ADDRESS_ID)
        {
            try
            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/UserAddress/GetUserAddress_ById/{ADDRESS_ID}";
                HttpResponseMessage response = await _httpClient.GetAsync(Url);

                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<UserAddressViewModel>(Content);
                }
                return null;
            }
            catch
            {
                throw;
            }

        }
        public async Task<UserAddressViewModel> GetUserAddress_UserById(int USER_ID)
        {
            try
            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/UserAddress/GetUserAddress_UserById/{USER_ID}";
                HttpResponseMessage response = await _httpClient.GetAsync(Url);

                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<UserAddressViewModel>(Content);
                }
                return null;
            }
            catch
            {
                throw;
            }

        }
        public async Task<IList<UserAddressViewModel>> GETLIST_OfUSER_ADDRESS(int USER_ID)
        {
            try
            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/UserAddress/GETLIST_OfUSER_ADDRESS/{USER_ID}";

                HttpResponseMessage response = await _httpClient.GetAsync(Url);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    var info = JsonConvert.DeserializeObject<List<UserAddressViewModel>>(content);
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

        public async Task<bool> DELETE_UserAddress(int ADDRESS_ID)
        {
            string url = $"{liveUrlViewModel.LiveURL}/api/UserAddress/DELETE_UserAddress/{ADDRESS_ID}";

            var response = await _httpClient.DeleteAsync(url);

            return response.IsSuccessStatusCode;
        }

        public async Task<int> SET_DEFAULT_USER_ADDRESS(int USER_ID, int ADDRESS_ID)
        {
            try
            {
                var requestData = new
                {
                    USER_ID = USER_ID,
                    ADDRESS_ID = ADDRESS_ID
                };

                var json = JsonConvert.SerializeObject(requestData);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                string Url = $"{liveUrlViewModel.LiveURL}/api/UserAddress/SetDefaultUserAddress/{USER_ID}/{ADDRESS_ID}";

                HttpResponseMessage response = await _httpClient.PostAsync(Url, content);

                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    return Convert.ToInt32(responseContent);
                }
                else
                {
                    return 0; 
                }
            }
            catch
            {
                return 0;
            }
        }
    }
}
