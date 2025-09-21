using SIM.Models.Account_Layer;

namespace SIM.Models.Service
{
    public class SIMpackage
    {
        public int Id { get; set; }
        public int PackageId { get; set; }
        public package package { get; set; }
        public DateTime Startdate { get; set; }
        public DateTime Enddate { get; set; }
        public int SIMCardId { get; set; }
        public SIMCard SIMCard { get; set; }
        public bool AutoRenew { get; set; }

    }
}
