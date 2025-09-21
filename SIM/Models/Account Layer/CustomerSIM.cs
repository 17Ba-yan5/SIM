namespace SIM.Models.Account_Layer
{
    public class CustomerSIM
    {
        public int MappingID { get; set; }  
        public int CustomerId { get; set; }
        public Customer Customer { get; set; }
        public int SIMCardId { get; set; }
        public SIMCard SIMCard { get; set; }
        public DateTime Startdate { get; set; } 
        public DateTime Enddate { get; set; }   
    }
}
