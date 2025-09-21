using SIM.Models.NotificationsAndSupport;

namespace SIM.Models.Account_Layer
{
    public class Customer:AppUser
    {
        public string Address { get; set; }
        public int NationalID { get; set; }
        public ICollection <CustomerSIM> CustomerSIM { get; set; }
        public ICollection<Notification> Notification { get; set; }
        public ICollection<SupportTicket> SupportTicket { get; set; }


    }
}
