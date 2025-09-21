using SIM.Models.Account_Layer;

namespace SIM.Models.Payments
{
    public class Payment
    {
        public int Id { get; set; }

        public int SIMCardId { get; set; }
        public SIMCard SIMCard { get; set; }

        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public string Method { get; set; }
        public int RechargeCardId { get; set; }
        public RechargeCard RechargeCard { get; set; }
    }
}
