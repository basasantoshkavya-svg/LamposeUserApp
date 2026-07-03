using LAMPOSE.ViewModels.CommonViewModels;
using LAMPOSE.ViewModels.StayInViewModels;
using Newtonsoft.Json;
using System.Net.Http;
using System.Text;

namespace LAMPOSE.Services.StayInServices
{
    public class BookingMasterServices : IBookingMasterServices
    {
        public LiveUrlViewModel liveUrlViewModel = new LiveUrlViewModel();
        private readonly HttpClient _httpClient;
        public BookingMasterServices(HttpClient httpClient)
        {
            //HttpClientHandler clientHandler = new HttpClientHandler();
            //clientHandler.ServerCertificateCustomValidationCallback += (sender, cert, chain, sslPolicyErrors) => { return true; };
            //clientHandler.SslProtocols = SslProtocols.Tls;
            //HttpClient client = new HttpClient(clientHandler);
            //_httpClient = client;

            _httpClient = httpClient;
        }

        public async Task<int> AddUpdate_Booking(BookingMasterViewModels bookingVm)
        {
            var result1 = JsonConvert.SerializeObject(bookingVm);
            var content = new StringContent(result1, Encoding.UTF8, "application/json");

            string Url = $"{liveUrlViewModel.LiveURL}/api/BookingMaster/AddUpdate_Booking";

            HttpResponseMessage response = await _httpClient.PostAsync(Url, content);

            if (response.IsSuccessStatusCode)
            {
                var Content = await response.Content.ReadAsStringAsync();

                return Convert.ToInt32(Content); 
            }
            else
            {
                return 0;
            }
        }

        //public async Task<bool> AddUpdate_Booking(BookingMasterViewModels bookingVm)
        //{
        //    try
        //    {
        //        var result1 = JsonConvert.SerializeObject(bookingVm);
        //        var content = new StringContent(result1, Encoding.UTF8, "application/json");
        //        //var List<UnitMasterViewModels>info = JsonConvert.DeserializeObject<List<UnitMasterViewModels>>(Content);
        //        string Url = $"{liveUrlViewModel.LiveURL}/api/BookingMaster/AddUpdate_Booking";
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

        public async Task<BookingMasterViewModels> BOOKING_MASTER_BYID(int BOOKING_ID)
        {
            try
            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/BookingMaster/BOOKING_MASTER_BYID/{BOOKING_ID}";
                HttpResponseMessage response = await _httpClient.GetAsync(Url);

                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<BookingMasterViewModels>(Content);
                }
                return null;
            }
            catch
            {
                throw;
            }
        }
        public async Task<IList<CancelBookingViewModel>> CancelBooking()
        {
            try
            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/BookingMaster/CancelBooking";
                HttpResponseMessage response = await _httpClient.GetAsync(Url);

                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<IList<CancelBookingViewModel>>(Content);
                }
                return null;
            }
            catch
            {
                throw;
            }
        }
        public async Task<IList<BookingMasterViewModels>> GETLIST_STP_BOOKING_MASTER(int PROPERTY_ID, int USER_ID, int id, string SearchText)
        {

            try
            {
                string search = string.IsNullOrEmpty(SearchText) ? "null" : SearchText;

                string Url = $"{liveUrlViewModel.LiveURL}/api/BookingMaster/GETLIST_STP_BOOKING_MASTER/{PROPERTY_ID}/{USER_ID}/{id}/{search}";
                HttpResponseMessage response = await _httpClient.GetAsync(Url);

                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<IList<BookingMasterViewModels>>(Content);
                }
                return null;
            }
            catch
            {
                throw;
            }
        }

        //public async Task<IList<BookingMasterViewModels>> GET_BOOKING_LIST_STP_BOOKING_MASTER(int USER_ID, int BOOKING_STATUS)
        //{
        //    try
        //    {
        //        string Url = $"{liveUrlViewModel.LiveURL}/api/BookingMaster/GET_BOOKING_LIST_STP_BOOKING_MASTER/{USER_ID}/{BOOKING_STATUS}";
        //        HttpResponseMessage response = await _httpClient.GetAsync(Url);

        //        if (response.IsSuccessStatusCode)
        //        {
        //            var Content = await response.Content.ReadAsStringAsync();
        //            return JsonConvert.DeserializeObject<IList<BookingMasterViewModels>>(Content);
        //        }
        //        return null;
        //    }
        //    catch
        //    {
        //        throw;
        //    }
        //}

        public async Task<int> GET_BOOKING_LIST_STP_BOOKING_MASTER( int USER_ID, int BOOKING_STATUS)
        {
            try
            {
                string Url =
                    $"{liveUrlViewModel.LiveURL}/api/BookingMaster/GET_BOOKING_LIST_STP_BOOKING_MASTER/{USER_ID}/{BOOKING_STATUS}";

                HttpResponseMessage response =
                    await _httpClient.GetAsync(Url);

                if (response.IsSuccessStatusCode)
                {
                    var Content =
                        await response.Content.ReadAsStringAsync();

                    return JsonConvert.DeserializeObject<int>(Content);
                }

                return 0;
            }
            catch
            {
                throw;
            }
        }

    }
}
