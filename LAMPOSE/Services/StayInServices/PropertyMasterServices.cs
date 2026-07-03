using LAMPOSE.ViewModels.CommonViewModels;
using LAMPOSE.ViewModels.StayInViewModels;
using Newtonsoft.Json;
using System;
using System.Data;
using System.Net.Http.Json;

namespace LAMPOSE.Services.StayInServices
{
    public class PropertyMasterServices : IPropertyMasterServices
    {

        public LiveUrlViewModel liveUrlViewModel = new LiveUrlViewModel();
        private readonly HttpClient _httpClient;
        public PropertyMasterServices(HttpClient httpClient)
        {
            //HttpClientHandler clientHandler = new HttpClientHandler();
            //clientHandler.ServerCertificateCustomValidationCallback += (sender, cert, chain, sslPolicyErrors) => { return true; };
            //clientHandler.SslProtocols = SslProtocols.Tls;
            //HttpClient client = new HttpClient(clientHandler);
            //_httpClient = client;

            _httpClient = httpClient;
        }
        public async Task<bool> ADDUPDATE_PROPERTYMASTER(PropertyMasterViewModels PropertyMasterVM, DataTable objAmenity_MappingViewModels, DataTable objRoomType)
        {
            try
            {
            
            string[] paramList = new string[2];
            paramList[0] = JsonConvert.SerializeObject(PropertyMasterVM);
            paramList[1] = JsonConvert.SerializeObject(objAmenity_MappingViewModels);
            paramList[2] = JsonConvert.SerializeObject(objRoomType);

            string url = $"{liveUrlViewModel.LiveURL}/api/PropertyMaster/ADDUPDATE_PROPERTYMASTER";
            var response = await _httpClient.PostAsJsonAsync(url, paramList);

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                return Convert.ToBoolean(content);
            }

            return false;
            }
            catch
            {
                 throw;
            }
        }
        
        //public async Task<bool> ADDUPDATE_PROPERTYMASTER(DataTable objPropertyMasterViewModels, int USERId, int AMENITY_MASTER_ID, int IS_AVAILABLE, int IS_PAID, decimal AMENITY_COST, int PROPERTY_ID)
        //{
        //    try
        //    {
        //        string[] para = new string[7];

        //        para[0] = USERId.ToString();
        //        para[1] = AMENITY_MASTER_ID.ToString();
        //        para[2] = IS_AVAILABLE.ToString();
        //        para[3] = IS_PAID.ToString();
        //        para[4] = AMENITY_COST.ToString();
        //        para[5] = PROPERTY_ID.ToString();
        //        para[6] = JsonConvert.SerializeObject(objPropertyMasterViewModels);

        //        string Url = $"{liveUrlViewModel.LiveURL}/api/PropertyMaster/ADDUPDATE_PROPERTYMASTER";

        //        var apiResponse = await _httpClient.PostAsJsonAsync(Url, para);

        //        if (apiResponse.IsSuccessStatusCode)
        //        {
        //            var Content = await apiResponse.Content.ReadAsStringAsync();
        //            return Convert.ToBoolean(Content);
        //        }

        //        return false;
        //    }
        //    catch
        //    {
        //        throw;
        //    }
        //}

        public async Task<bool> DeleteProperty_Master(int PROPERTY_ID, int USER_ID)
        {

            try
            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/PropertyMaster/DeleteProperty_Master/{PROPERTY_ID}/{USER_ID}";
                HttpResponseMessage response = await _httpClient.GetAsync(Url);

                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    return Convert.ToBoolean(Content);
                }
                return false;
            }
            catch
            {
                throw;
            }
        }

        public async Task<PropertyMasterViewModels> GetProperty_MasterById(int PROPERTY_ID)
        {
            try
            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/PropertyMaster/GetProperty_MasterById/{PROPERTY_ID}";
                HttpResponseMessage response = await _httpClient.GetAsync(Url);

                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<PropertyMasterViewModels>(Content);
                }
                return null;
            }
            catch
            {
                throw;
            }
        }

        public async Task<IList<PropertyMasterViewModels>> GetProperty_MasterList(int USER_ID, int PROPERTY_TYPE_ID)
        {
            try
            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/PropertyMaster/GetProperty_MasterList/{USER_ID}/{PROPERTY_TYPE_ID}";
                HttpResponseMessage response = await _httpClient.GetAsync(Url);

                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<IList<PropertyMasterViewModels>>(Content);
                }
                return null;
            }
            catch
            {
                throw;
            }
        }


        public async Task<IList<PropertyMasterViewModels>> Property_Master_Filter_List(int USER_ID, int PROPERTY_TYPE_ID, string GenderTypes, string RoomTypeIds, string MinPrice, string MaxPrice, string SearchText)
        {
            try
            {
                // ✅ HANDLE NULL VALUES
                string gender = string.IsNullOrEmpty(GenderTypes) ? "null" : GenderTypes;
                string room = string.IsNullOrEmpty(RoomTypeIds) ? "null" : RoomTypeIds;
                string min = string.IsNullOrEmpty(MinPrice) ? "0" : MinPrice;
                string max = string.IsNullOrEmpty(MaxPrice) ? "0" : MaxPrice;
                string search = string.IsNullOrEmpty(SearchText) ? "null" : SearchText;

                // ✅ SAFE URL
                string Url = $"{liveUrlViewModel.LiveURL}/api/PropertyMaster/Property_Master_Filter_List/" +
                             $"{USER_ID}/{PROPERTY_TYPE_ID}/{gender}/{room}/{min}/{max}/{search}";

                HttpResponseMessage response = await _httpClient.GetAsync(Url);

                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<IList<PropertyMasterViewModels>>(Content);
                }

                return new List<PropertyMasterViewModels>();
            }
            catch (Exception ex)
            {
                Console.WriteLine("API Error: " + ex.Message);
                return new List<PropertyMasterViewModels>();
            }
        }

        public async Task<HostelFiltersAndListViewModel> GET_HOSTEL_FILTERS_AND_LIST(string GenderTypes, string RoomTypeIds, decimal? MinPrice, decimal? MaxPrice)
        {
            try
            {
                string gender = string.IsNullOrEmpty(GenderTypes) ? "null" : GenderTypes;
                string room = string.IsNullOrEmpty(RoomTypeIds) ? "null" : RoomTypeIds;
                string min = MinPrice.HasValue ? MinPrice.Value.ToString() : "0";
                string max = MaxPrice.HasValue ? MaxPrice.Value.ToString() : "0";

                string Url = $"{liveUrlViewModel.LiveURL}/api/PropertyMaster/GET_HOSTEL_FILTERS_AND_LIST/{gender}/{room}/{min}/{max}";
                HttpResponseMessage response = await _httpClient.GetAsync(Url);

                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<HostelFiltersAndListViewModel>(Content);
                }

                return null;
            }
            catch (Exception e)
            {
                throw;
            }
        }

    }
}
