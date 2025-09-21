using SIM.Models.Payments;
using SIM.Models.Service;
using SIM.Models.UsageTracking;

namespace SIM.Models.Account_Layer
{
    public class SIMCard
    {
        public int Id { get; set; }

        public string PhoneNumber { get; set; }
        public string IMSI { get; set; }
        public DateTime activatyDate { get; set; }
        public  string status { get; set; }
        public ICollection<CustomerSIM> CustomerSIM { get; set; }

        public ICollection<SIMpackage> SIMpackage { get; set; }
        public ICollection<Payment> Payment { get; set; }
        public ICollection<Bill> Bill { get; set; }
        public ICollection<UsageRecord> UsageRecords { get; set; }
        public Balance Balance { get; set; }

    }
}
