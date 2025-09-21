using SIM.Models.Account_Layer;

namespace SIM.Models.Payments
{
    public class Bill
    {
        public int Id { get; set; }

        public int SIMCardId { get; set; }
        public SIMCard SIMCard { get; set; }

        public string MonthYear { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime DueDate { get; set; }
        public bool IsPaid { get; set; }
    }
}
