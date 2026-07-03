using LAMPOSE.ViewModels.CommonViewModels;
using Newtonsoft.Json;
using System.Text;

namespace LAMPOSE.Services.CommonServices
{
    public class StayCouponsServices : IStayCouponsServices
    {
        public LiveUrlViewModel liveUrlViewModel = new LiveUrlViewModel();
        private readonly HttpClient _httpClient;

        public StayCouponsServices(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        public async Task<bool> ADDUPDATE_ST_COUPONS(StayCouponsViewModels CouponsVm)
        {
            try
            {
                var result1 = JsonConvert.SerializeObject(CouponsVm);
                var content = new StringContent(result1, Encoding.UTF8, "application/json");
                string Url = $"{liveUrlViewModel.LiveURL}/api/StayCoupons/ADDUPDATE_ST_COUPONS";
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

        public async Task<StayCouponsViewModels> ST_COUPONS_BY_ID(int COUPON_ID)
        {
            try

            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/StayCoupons/ST_COUPONS_BY_ID/{COUPON_ID}";
                HttpResponseMessage response = await _httpClient.GetAsync(Url);
                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    var info = JsonConvert.DeserializeObject<StayCouponsViewModels>(Content);
                    return (StayCouponsViewModels)await Task.FromResult(info);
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

        public async Task<IList<StayCouponsViewModels>> ST_COUPONS_LIST()
        {

            try
            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/StayCoupons/ST_COUPONS_LIST";
                HttpResponseMessage response = await _httpClient.GetAsync(Url);
                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    var info = JsonConvert.DeserializeObject<List<StayCouponsViewModels>>(Content);
                    return (IList<StayCouponsViewModels>)await Task.FromResult(info);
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
