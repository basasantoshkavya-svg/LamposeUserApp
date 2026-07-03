using LAMPOSE.ViewModels.CommonViewModels;
using LAMPOSE.ViewModels.StayInViewModels;
using Newtonsoft.Json;

namespace LAMPOSE.Services.StayInServices
{
    public class StayTypeServices : IStayTypeServices
    {
        public LiveUrlViewModel liveUrlViewModel = new LiveUrlViewModel();
        private readonly HttpClient _httpClient;
        public StayTypeServices(HttpClient httpClient)
        {
            //HttpClientHandler clientHandler = new HttpClientHandler();
            //clientHandler.ServerCertificateCustomValidationCallback += (sender, cert, chain, sslPolicyErrors) => { return true; };
            //clientHandler.SslProtocols = SslProtocols.Tls;
            //HttpClient client = new HttpClient(clientHandler);
            //_httpClient = client;

            _httpClient = httpClient;
        }
        public async Task<IList<DropDownViewModels>> GetStayType_DD(int MF_ID)
        {
            try
            {
                //   LiveUr
                string Url = $"{liveUrlViewModel.LiveURL}/api/StayType/GetStayType_DD/{MF_ID}";
                // client.BaseAddress = new Uri(Url);
                HttpResponseMessage response = await _httpClient.GetAsync(Url);
                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    var info = JsonConvert.DeserializeObject<List<DropDownViewModels>>(Content);
                    return (IList<DropDownViewModels>)await Task.FromResult(info);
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
