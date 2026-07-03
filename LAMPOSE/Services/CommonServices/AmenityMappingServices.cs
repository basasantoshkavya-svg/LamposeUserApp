using LAMPOSE.ViewModels.CommonViewModels;
using Newtonsoft.Json;
using System.Net.Http;

namespace LAMPOSE.Services.CommonServices
{
    public class AmenityMappingServices : IAmenityMappingServices
    {
        public LiveUrlViewModel liveUrlViewModel = new LiveUrlViewModel();
        private readonly HttpClient _httpClient;

        public AmenityMappingServices(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        public async Task<IList<Amenity_MappingViewModels>> GetListOf_AMENITYMAPPING(int PROPERTY_ID)
        {
            try
            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/AmenityMapping/GetListOf_AMENITYMAPPING/{PROPERTY_ID}";
                HttpResponseMessage response = await _httpClient.GetAsync(Url);

                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<IList<Amenity_MappingViewModels>>(Content);
                }
                return null;
            }
            catch
            {

                throw;
            }
        }

        public async Task<Amenity_MappingViewModels> Get_AMENITYMAPPING_BYID(int ID)
        {
            try
            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/AmenityMapping/AMENITYMAPPING_BYID/{ID}";
                HttpResponseMessage response = await _httpClient.GetAsync(Url);

                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<Amenity_MappingViewModels>(Content);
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
