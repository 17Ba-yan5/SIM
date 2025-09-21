namespace SIM.Models.Service
{
    public class AddonService
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public decimal Price { get; set; }
        public ICollection<PackageAddonService> PackageAddonServices { get; set; }
    }
}
