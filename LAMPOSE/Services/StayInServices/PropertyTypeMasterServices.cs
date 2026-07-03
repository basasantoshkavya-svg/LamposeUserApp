using LAMPOSE.ViewModels.CommonViewModels;
using LAMPOSE.ViewModels.StayInViewModels;
using Newtonsoft.Json;
using System.Text;

namespace LAMPOSE.Services.StayInServices
{
    public class PropertyTypeMasterServices : IPropertyTypeMasterServices
    {
        public LiveUrlViewModel liveUrlViewModel = new LiveUrlViewModel();
        private readonly HttpClient _httpClient;
        public PropertyTypeMasterServices(HttpClient httpClient)
        {
            //HttpClientHandler clientHandler = new HttpClientHandler();
            //clientHandler.ServerCertificateCustomValidationCallback += (sender, cert, chain, sslPolicyErrors) => { return true; };
            //clientHandler.SslProtocols = SslProtocols.Tls;
            //HttpClient client = new HttpClient(clientHandler);
            //_httpClient = client;

            _httpClient = httpClient;
        }
        public async Task<bool> AddUpdate_PropertyType(PropertyTypeMasterViewModels PropertyTypeVM)
        {
            try
            {
                var result1 = JsonConvert.SerializeObject(PropertyTypeVM);
                var content = new StringContent(result1, Encoding.UTF8, "application/json");
                string Url = $"{liveUrlViewModel.LiveURL}/api/PropertyTypeMaster/AddUpdate_PropertyType";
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
        

        public async Task<bool> DeletePropertyType(int PROPERTY_TYPE_ID, int USER_ID)
        {
            try
            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/PropertyTypeMaster/DeletePropertyType/{PROPERTY_TYPE_ID}/{USER_ID}";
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

        public async Task<PropertyTypeMasterViewModels> GetPropertyTypeById(int PROPERTY_TYPE_ID)
        {
            try

            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/PropertyTypeMaster/GetPropertyTypeById/{PROPERTY_TYPE_ID}";
                HttpResponseMessage response = await _httpClient.GetAsync(Url);
                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    var info = JsonConvert.DeserializeObject<PropertyTypeMasterViewModels>(Content);
                    return (PropertyTypeMasterViewModels)await Task.FromResult(info);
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

        public async Task<IList<PropertyTypeMasterViewModels>> GetPropertyTypeList()
        {
            try
            {
                //   LiveUr
                string Url = $"{liveUrlViewModel.LiveURL}/api/PropertyTypeMaster/GetPropertyTypeList";
                // client.BaseAddress = new Uri(Url);
                HttpResponseMessage response = await _httpClient.GetAsync(Url);
                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    var info = JsonConvert.DeserializeObject<List<PropertyTypeMasterViewModels>>(Content);
                    return (IList<PropertyTypeMasterViewModels>)await Task.FromResult(info);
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

        public async Task<IList<PropertyTypeMasterViewModels>> GetPROPERTY_TYPE_DD()
        {
            try
            {
                //   LiveUr
                string Url = $"{liveUrlViewModel.LiveURL}/api/PropertyTypeMaster/GetPROPERTY_TYPE_DD";
                // client.BaseAddress = new Uri(Url);
                HttpResponseMessage response = await _httpClient.GetAsync(Url);
                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    var info = JsonConvert.DeserializeObject<List<PropertyTypeMasterViewModels>>(Content);
                    return (IList<PropertyTypeMasterViewModels>)await Task.FromResult(info);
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
