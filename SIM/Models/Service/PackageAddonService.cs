namespace SIM.Models.Service
{
    public class PackageAddonService
    {
        public int Id { get; set; }

        public int packageId { get; set; }
        public package package { get; set; }

        public int AddonServiceId { get; set; }
        public AddonService AddonService { get; set; }
    }
}
