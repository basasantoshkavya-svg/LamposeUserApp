using LAMPOSE.ViewModels.CommonViewModels;
using LAMPOSE.ViewModels.FoodViewModels;
using Newtonsoft.Json;
using System.Text;

namespace LAMPOSE.Services.FoodServices
{
    public class Paymentservices : IPaymentServices
    {
        public LiveUrlViewModel liveUrlViewModel = new LiveUrlViewModel();
        private readonly HttpClient _httpClient;
        public Paymentservices(HttpClient httpClient)
        {
            //HttpClientHandler clientHandler = new HttpClientHandler();
            //clientHandler.ServerCertificateCustomValidationCallback += (sender, cert, chain, sslPolicyErrors) => { return true; };
            //clientHandler.SslProtocols = SslProtocols.Tls;
            //HttpClient client = new HttpClient(clientHandler);
            //_httpClient = client;

            _httpClient = httpClient;
        }
        public async Task<bool> Payments_Add(PaymentViewModels PaymentVm)
        {
            try
            {
                var result1 = JsonConvert.SerializeObject(PaymentVm);
                var content = new StringContent(result1, Encoding.UTF8, "application/json");
                //var List<UnitMasterViewModels>info = JsonConvert.DeserializeObject<List<UnitMasterViewModels>>(Content);
                string Url = $"{liveUrlViewModel.LiveURL}/api/Payment/Payments_Add";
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

        public async Task<IList<PaymentViewModels>> Payments_ById(int PaymentId)
        {
            try
            {
                string Url =
                    $"{liveUrlViewModel.LiveURL}/api/Payment/Payments_ById/{PaymentId}";

                HttpResponseMessage response = await _httpClient.GetAsync(Url);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<List<PaymentViewModels>>(content);
                }

                return null;
            }
            catch
            {
                throw;
            }
        }

        public async Task<IList<PaymentViewModels>> Payments_List(int OrderId)
        {
            try
            {
                string Url =
                    $"{liveUrlViewModel.LiveURL}/api/Payment/Payments_ById/{OrderId}";

                HttpResponseMessage response = await _httpClient.GetAsync(Url);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<List<PaymentViewModels>>(content);
                }

                return null;
            }
            catch
            {
                throw;
            }
        }

        public async Task<IList<MFViewModels>> MF_PAYMENT_LIST()
        {
        try
            {
                string Url =
                    $"{liveUrlViewModel.LiveURL}/api/Payment/MF_PAYMENT_LIST";

                HttpResponseMessage response = await _httpClient.GetAsync(Url);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<List<MFViewModels>>(content);
                }

                return null;
            }
            catch
            {
                throw;
            }        }
    }
}
