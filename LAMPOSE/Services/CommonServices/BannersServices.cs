using LAMPOSE.ViewModels.CommonViewModels;
using Newtonsoft.Json;
using System.Text;

namespace LAMPOSE.Services.CommonServices
{
    public class BannersServices : IBannersServices
    {
        public LiveUrlViewModel liveUrlViewModel = new LiveUrlViewModel();
        private readonly HttpClient _httpClient;

        public BannersServices(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<bool> ADDUPDATE_AD_FD_BANNERS(BannersViewModels BannersVm)
        {
            try
            {
                var result1 = JsonConvert.SerializeObject(BannersVm);
                var content = new StringContent(result1, Encoding.UTF8, "application/json");
                string Url = $"{liveUrlViewModel.LiveURL}/api/Banners/ADDUPDATE_AD_FD_BANNERS";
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

        public async Task<IList<BannersViewModels>> GET_AD_FD_BANNERS(int MODULE_ID)
        {
            try
            {
                //   LiveUr
                string Url = $"{liveUrlViewModel.LiveURL}/api/Banners/GET_AD_FD_BANNERS/{MODULE_ID}";
                // client.BaseAddress = new Uri(Url);
                HttpResponseMessage response = await _httpClient.GetAsync(Url);
                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    var info = JsonConvert.DeserializeObject<List<BannersViewModels>>(Content);
                    return (IList<BannersViewModels>)await Task.FromResult(info);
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

        public async Task<BannersViewModels> GET_AD_FD_BANNER_BY_ID(int BANNER_ID)
        {
            try

            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/Banners/GET_AD_FD_BANNER_BY_ID/{BANNER_ID}";
                HttpResponseMessage response = await _httpClient.GetAsync(Url);
                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    var info = JsonConvert.DeserializeObject<BannersViewModels>(Content);
                    return (BannersViewModels)await Task.FromResult(info);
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
