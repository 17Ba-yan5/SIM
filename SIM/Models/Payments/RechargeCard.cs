namespace SIM.Models.Payments
{
    public class RechargeCard
    {
        public int Id { get; set; }
        public string SerialNumber { get; set; }
        public string PinCode { get; set; }
        public decimal Value { get; set; }
        public DateTime ExpiryDate { get; set; }
        public string Status { get; set; }
        public ICollection<Payment> Payment { get; set; }
    }
}
