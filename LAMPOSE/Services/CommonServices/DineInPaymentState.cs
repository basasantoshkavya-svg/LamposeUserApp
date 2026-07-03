namespace LAMPOSE.Services.CommonServices
{
    public class DineInPaymentState
    {
        public decimal BillAmount { get; set; }
        public int CouponId { get; set; }
        public int BookingId { get; set; }

        public void Clear()
        {
            BillAmount = 0;
            CouponId = 0;
            BookingId = 0;
        }
    }
}
