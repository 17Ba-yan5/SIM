using SIM.Models.Account_Layer;

namespace SIM.Models.UsageTracking
{
    public class UsageRecord
    {
        public int Id { get; set; }

        public int SIMCardId { get; set; }
        public SIMCard SIMCard { get; set; }

        public string Type { get; set; } 
        public double Quantity { get; set; }
        public DateTime Date { get; set; }
    }
}
