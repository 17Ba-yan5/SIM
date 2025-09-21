using SIM.Models.Account_Layer;

namespace SIM.Models.NotificationsAndSupport
{
    public class Notification
    {
        public int Id { get; set; }

        public int CustomerId { get; set; }
        public Customer Customer { get; set; }

        public string Title { get; set; }
        public string Message { get; set; }
        public DateTime Date { get; set; }
        public bool IsRead { get; set; }
    }
}
