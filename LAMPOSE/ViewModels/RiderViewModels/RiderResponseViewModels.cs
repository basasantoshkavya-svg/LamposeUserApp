namespace LAMPOSE.ViewModels.RiderViewModels
{
    public class RiderResponseViewModels
    {
        public int PrimaryKeyId { get; set; }
        public int OrderId { get; set; }
        public int RiderId { get; set; }
        public int RiderResponseStatus { get; set; }
        public int Online_Offline_Status { get; set; }
        public float Latitude { get; set; }
        public float Longitude { get; set; }
        public int Rider_Available_Status { get; set; }
        public int Id { get; set; }
        public int RestaurantId { get; set; }
        public int AssignStatus { get; set; }
        public int UserId { get; set; }
    }

    public class RiderViewModels
    {
        public int Rider_Id { get; set; }
        public int UserId { get; set; }
        public int ZoneId { get; set; }
        public int VehicleType { get; set; }
        public string VehicleNumber { get; set; }
        public string DrivingLicenseNo { get; set; }
        public DateTime LicenseEpireDate { get; set; }
        public string AadhaarNumber { get; set; }
        public string PanNumber { get; set; }
        public decimal CurrentLatitude { get; set; }
        public decimal CurrentLongitude { get; set; }
        public int is_Available { get; set; }
        public int ApprovalStatus { get; set; }
        public decimal AverageRating { get; set; }
        public int TotalRatings { get; set; }
        public int TotalDeliveries { get; set; }
        public decimal TotalEarnings { get; set; }
        public string aadhar_image { get; set; }
        public string profile_image { get; set; }
        public string license_image { get; set; }
        public int is_verified { get; set; }
        public int is_submit { get; set; }
        public string WhatsAPP_Number { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string PinCode { get; set; }
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }

        public string aadhar_back_image { get; set; }
        public string license_back_image { get; set; }
        public string pan_image { get; set; }
        public string pan_back_image { get; set; }

    }
}
