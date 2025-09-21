using SIM.Models.Account_Layer;

namespace SIM.Models.NotificationsAndSupport
{
    public class SupportTicket
    {
        public int Id { get; set; }

        public int CustomerId { get; set; }
        public Customer Customer { get; set; }

        public string Subject { get; set; }
        public string Status { get; set; }
        public DateTime OpenedDate { get; set; }
    }
}
