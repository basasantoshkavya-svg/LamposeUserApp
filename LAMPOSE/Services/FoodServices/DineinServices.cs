using LAMPOSE.ViewModels.CommonViewModels;
using LAMPOSE.ViewModels.FoodViewModels;
using Newtonsoft.Json;
using System.Data;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;

namespace LAMPOSE.Services.FoodServices
{
    public class DineinServices : IDineinServices
    {
        public LiveUrlViewModel liveUrlViewModel = new LiveUrlViewModel();
        private readonly HttpClient _httpClient;
        public DineinServices(HttpClient httpClient)
        {
            //HttpClientHandler clientHandler = new HttpClientHandler();
            //clientHandler.ServerCertificateCustomValidationCallback += (sender, cert, chain, sslPolicyErrors) => { return true; };
            //clientHandler.SslProtocols = SslProtocols.Tls;
            //HttpClient client = new HttpClient(clientHandler);
            //_httpClient = client;

            _httpClient = httpClient;
        }
        public async Task<IList<DineinViewModels>> GetDineSlotsByRestaurant(int RESTAURANT_ID)
        {
            try
            {
                string Url =
                    $"{liveUrlViewModel.LiveURL}/api/DineIn/GetDineSlotsByRestaurant/{RESTAURANT_ID}";

                HttpResponseMessage response = await _httpClient.GetAsync(Url);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<List<DineinViewModels>>(content);
                }

                return null;
            }
            catch
            {
                throw;
            }
        }



        //public async Task<IList<DINE_SLOT_BOOKING>> GetListDine_Bookings(int USER_ID, int RESTAURANT_ID, DateTime? BOOKING_DATE)
        //{
        //    try
        //    {
        //        string Url = $"{liveUrlViewModel.LiveURL}/api/DineIn/GetListDine_Bookings?";

        //        List<string> queryParams = new List<string>();

        //        if (USER_ID > 0)
        //        {
        //            queryParams.Add($"USER_ID={USER_ID}");
        //        }

        //        if (RESTAURANT_ID > 0)
        //        {
        //            queryParams.Add($"RESTAURANT_ID={RESTAURANT_ID}");
        //        }

        //        if (BOOKING_DATE.HasValue)
        //        {
        //            queryParams.Add($"BOOKING_DATE={BOOKING_DATE.Value:yyyy-MM-dd}");
        //        }

        //        Url += string.Join("&", queryParams);

        //        HttpResponseMessage response = await _httpClient.GetAsync(Url);

        //        if (response.IsSuccessStatusCode)
        //        {
        //            var content = await response.Content.ReadAsStringAsync();
        //            return JsonConvert.DeserializeObject<List<DINE_SLOT_BOOKING>>(content);
        //        }

        //        return null;
        //    }
        //    catch
        //    {
        //        throw;
        //    }
        //}

        public async Task<IList<DINE_SLOT_BOOKING>> GetListDine_Bookings(
    int USER_ID,
    int RESTAURANT_ID,
   string BOOKING_DATE)
        {
            try
            {
                //string url = $"{liveUrlViewModel.LiveURL}/api/DineIn/GetListDine_Bookings";

                //List<string> queryParams = new();

                //if (USER_ID > 0)
                //    queryParams.Add($"USER_ID={USER_ID}");

                //if (RESTAURANT_ID > 0)
                //    queryParams.Add($"RESTAURANT_ID={RESTAURANT_ID}");

                //if (BOOKING_DATE.HasValue)
                //    queryParams.Add($"BOOKING_DATE={BOOKING_DATE.Value:yyyy-MM-dd}");

                //if (queryParams.Any())
                //    url += "?" + string.Join("&", queryParams);


                string url = $"{liveUrlViewModel.LiveURL}/api/DineIn/GetListDine_Bookings/{USER_ID}/{RESTAURANT_ID}/{BOOKING_DATE}";


                var response = await _httpClient.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                    return new List<DINE_SLOT_BOOKING>();

                var content = await response.Content.ReadAsStringAsync();

                return JsonConvert.DeserializeObject<List<DINE_SLOT_BOOKING>>(content)
                       ?? new List<DINE_SLOT_BOOKING>();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return new List<DINE_SLOT_BOOKING>();
            }
        }
        //public async Task<bool> AddUpdate_DineBooking(DINE_SLOT_BOOKING DineInBookingVM)
        //{
        //    try
        //    {
        //        var result1 = JsonConvert.SerializeObject(DineInBookingVM);
        //        var content = new StringContent(result1, Encoding.UTF8, "application/json");
        //        //var List<UnitMasterViewModels>info = JsonConvert.DeserializeObject<List<UnitMasterViewModels>>(Content);
        //        string Url = $"{liveUrlViewModel.LiveURL}/api/DineIn/AddUpdate_DineBooking";
        //        // client.BaseAddress = new Uri(Url);
        //        HttpResponseMessage response = await _httpClient.PostAsync(Url, content);
        //        if (response.IsSuccessStatusCode)
        //        {
        //            var Content = await response.Content.ReadAsStringAsync();

        //            return await Task.FromResult(Convert.ToBoolean(Content));
        //        }
        //        else
        //        {
        //            return false;
        //        }
        //    }
        //    catch
        //    {
        //        throw;
        //    }
        //}

        public async Task<int> AddUpdate_DineBooking(DINE_SLOT_BOOKING DineInBookingVM)
        {
            string url = $"{liveUrlViewModel.LiveURL}/api/DineIn/AddUpdate_DineBooking";

            var response = await _httpClient.PostAsJsonAsync(url, DineInBookingVM);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<int>();
            }

            return 0;
        }

        public async Task<DINE_SLOT_BOOKING> DINE_SLOT_BOOKING_BY_ID(int BOOKING_ID)
        {
            try
            {
                string Url =
                    $"{liveUrlViewModel.LiveURL}/api/DineIn/DINE_SLOT_BOOKING_BY_ID/{BOOKING_ID}";

                HttpResponseMessage response = await _httpClient.GetAsync(Url);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<DINE_SLOT_BOOKING>(content);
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
