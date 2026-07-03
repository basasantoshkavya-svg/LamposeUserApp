using System.Net.Http.Json;

namespace LAMPOSE.Services.CommonServices
{
    public class FirebaseRealtimeService
    {
        private readonly HttpClient _httpClient;

        private readonly string firebaseUrl =
            "https://inventory-application-36077-default-rtdb.asia-southeast1.firebasedatabase.app";

        public FirebaseRealtimeService(
            HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<FirebaseRiderTracking>
            GetRiderLocation(int orderId)
        {
            return await _httpClient.GetFromJsonAsync<FirebaseRiderTracking>(
                $"{firebaseUrl}/RiderTracking/Order_{orderId}.json");
        }
    }

    public class FirebaseRiderTracking
    {
        public int RiderId { get; set; }

        public int OrderId { get; set; }

        public double Latitude { get; set; }

        public double Longitude { get; set; }
    }
}
