using SIM.Models.Account_Layer;

namespace SIM.Models.UsageTracking
{
    public class Balance
    {
        public int SIMCardId { get; set; }
        public SIMCard SIMCard { get; set; }

        public double VoiceBalance { get; set; }
        public double DataBalance { get; set; }
        public int SMSBalance { get; set; }
        public decimal CreditBalance { get; set; }
    }
}
