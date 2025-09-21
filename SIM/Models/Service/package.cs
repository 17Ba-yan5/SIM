namespace SIM.Models.Service
{
    public class package
    {
        public int Id { get; set; } 
        public string Name { get; set; }
        public string Type { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public ICollection<SIMpackage> SIMpackage { get; set; }
        public ICollection<PackageAddonService> PackageAddonService { get; set; }


    }
}
