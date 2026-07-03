using LAMPOSE.ViewModels.CommonViewModels;
using LAMPOSE.ViewModels.RiderViewModels;
using LAMPOSE.ViewModels.StayInViewModels;
using Newtonsoft.Json;

namespace LAMPOSE.Services.RiderServices
{
    public class RiderResponseServices :IRiderResponseServices
    {
        public LiveUrlViewModel liveUrlViewModel = new LiveUrlViewModel();
        private readonly HttpClient _httpClient;
        public RiderResponseServices(HttpClient httpClient)
        {
            //HttpClientHandler clientHandler = new HttpClientHandler();
            //clientHandler.ServerCertificateCustomValidationCallback += (sender, cert, chain, sslPolicyErrors) => { return true; };
            //clientHandler.SslProtocols = SslProtocols.Tls;
            //HttpClient client = new HttpClient(clientHandler);
            //_httpClient = client;

            _httpClient = httpClient;
        }

        public async Task<RiderResponseViewModels> Rider_Order_Assign_ById(int RiderId)
        {
            try
            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/RiderResponse/Rider_Order_Assign_ById/{RiderId}";
                HttpResponseMessage response = await _httpClient.GetAsync(Url);

                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<RiderResponseViewModels>(Content);
                }
                return null;
            }
            catch
            {
                throw;
            }
        }

        public async Task<RiderResponseViewModels> Rider_AssignOrder_ById(int OrderId)
        {
            try
            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/RiderResponse/Rider_AssignOrder_ById/{OrderId}";
                HttpResponseMessage response = await _httpClient.GetAsync(Url);

                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<RiderResponseViewModels>(Content);
                }
                return null;
            }
            catch
            {
                throw;
            }
        }

        public async Task<RiderViewModels> Get_RiderMaster_ById(int Rider_Id = 0, int UserId = 0)
        {
            try
            {
                string Url = $"{liveUrlViewModel.LiveURL}" + $"/api/Rider/Get_RiderMaster_ById" + $"?Rider_Id={Rider_Id}" + $"&UserId={UserId}";

                HttpResponseMessage response = await _httpClient.GetAsync(Url);

                if (response.IsSuccessStatusCode)
                {
                    var Content =
                        await response.Content.ReadAsStringAsync();

                    var info =
                        JsonConvert.DeserializeObject<RiderViewModels>(Content);

                    return info;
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
        //public async Task<RiderViewModels> Get_RiderMaster_ById(int Rider_Id, int UserId)
        //{
        //    try
        //    {
        //        string Url = $"{liveUrlViewModel.LiveURL}/api/Rider/Get_RiderMaster_ById/{Rider_Id}/{UserId}";
        //        HttpResponseMessage response = await _httpClient.GetAsync(Url);

        //        if (response.IsSuccessStatusCode)
        //        {
        //            var Content = await response.Content.ReadAsStringAsync();
        //            return JsonConvert.DeserializeObject<RiderViewModels>(Content);
        //        }
        //        return null;
        //    }
        //    catch
        //    {
        //        throw;
        //    }
        //}
    }
}
