using LAMPOSE.ViewModels.CommonViewModels;
using Newtonsoft.Json;
using System.Net.Http;

namespace LAMPOSE.Services.CommonServices
{
    public class ShareTypeServices : IShareTypeServices
    {
        public LiveUrlViewModel liveUrlViewModel = new LiveUrlViewModel();
        private readonly HttpClient _httpClient;

        public ShareTypeServices(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        public Task<bool> AddUpdate_ROOM_TYPE_MASTER(ShareTypeViewModels ShareTypeVm, int USER_ID)
        {
            throw new NotImplementedException();
        }

        public async Task<IList<ShareTypeViewModels>> LIST_AD_ST_ROOM_TYPE_MASTER()
        {
            try
            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/ShareType/LIST_AD_ST_ROOM_TYPE_MASTER/";
                HttpResponseMessage response = await _httpClient.GetAsync(Url);

                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<IList<ShareTypeViewModels>>(Content);
                }
                return null;
            }
            catch
            {

                throw;
            }
        }

        public Task<ShareTypeViewModels> ROOM_TYPE_MASTER_BYID(int ROOM_TYPE_ID)
        {
            throw new NotImplementedException();
        }

        public Task<IList<ShareTypeViewModels>> ROOM_TYPE_MASTER_DD()
        {
            throw new NotImplementedException();
        }

        public async Task<IList<ROOM_SHARING_TYPE>> GetLIST_ROOM_SHARING_TYPE(int PROPERTY_ID)
        {
            try
            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/ShareType/GetLIST_ROOM_SHARING_TYPE/{PROPERTY_ID}";

                HttpResponseMessage response = await _httpClient.GetAsync(Url);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    var info = JsonConvert.DeserializeObject<List<ROOM_SHARING_TYPE>>(content);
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
