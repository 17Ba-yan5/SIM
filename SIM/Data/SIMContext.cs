using Microsoft.EntityFrameworkCore;
using SIM.Models.Account_Layer;
using SIM.Models.NotificationsAndSupport;
using SIM.Models.Payments;
using SIM.Models.Service;
using SIM.Models.UsageTracking;

namespace SIM.Data
{
    public class SIMContext:DbContext 
    {
        public SIMContext(DbContextOptions<SIMContext> options) : base(options) { }
        //public virtual DbSet<AppUser>AppUser { get; set; }
        public virtual DbSet<Customer> Customer { get; set; }
        public virtual DbSet<CustomerSIM> CustomerSIM { get; set; }
        public virtual DbSet<SIMCard> SIMCard { get; set; }
        public virtual DbSet<package> package { get; set; }
        public virtual DbSet<PackageAddonService> PackageAddonService { get; set; }
        public virtual DbSet<AddonService> AddonService { get; set; }
        public virtual DbSet<SIMpackage> SIMpackage { get; set; }
        public virtual DbSet<RechargeCard> RechargeCard { get; set; }
        public virtual DbSet<Payment> Payment { get; set; }
        public virtual DbSet<Bill> Bill { get; set; }

        
        public virtual DbSet<UsageRecord> UsageRecord { get; set; }
        public virtual DbSet<Balance> Balance { get; set; }

        public virtual DbSet<Notification> Notifications { get; set; }
        public virtual DbSet<SupportTicket> SupportTickets { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CustomerSIM>()
                .HasKey(cs => cs.MappingID);

            modelBuilder.Entity<CustomerSIM>()
                .HasOne(cs => cs.Customer)
                .WithMany(c => c.CustomerSIM)
                .HasForeignKey(cs => cs.CustomerId);

            modelBuilder.Entity<CustomerSIM>()
                .HasOne(cs => cs.SIMCard)
                .WithMany(s => s.CustomerSIM)
                .HasForeignKey(cs => cs.SIMCardId);
            modelBuilder.Entity<Payment>()
    .HasOne(p => p.RechargeCard)
    .WithMany()
    .HasForeignKey(p => p.RechargeCardId)
    .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<SIMpackage>()
       .HasOne(sp => sp.SIMCard)
       .WithMany(s => s.SIMpackage)
       .HasForeignKey(sp => sp.SIMCardId);

            modelBuilder.Entity<SIMpackage>()
                .HasOne(sp => sp.package)
                .WithMany(p => p.SIMpackage)
                .HasForeignKey(sp => sp.PackageId);

            
            modelBuilder.Entity<PackageAddonService>()
                .HasOne(pas => pas.package)
                .WithMany(p => p.PackageAddonService)
                .HasForeignKey(pas => pas.packageId);

            modelBuilder.Entity<PackageAddonService>()
                .HasOne(pas => pas.AddonService)
                .WithMany(a => a.PackageAddonServices)
                .HasForeignKey(pas => pas.AddonServiceId);
            modelBuilder.Entity<Balance>()
              .HasKey(b => b.SIMCardId);

            modelBuilder.Entity<Balance>()
                .HasOne(b => b.SIMCard)
                .WithOne(s => s.Balance)
                .HasForeignKey<Balance>(b => b.SIMCardId);

            modelBuilder.Entity<CustomerSIM>()
                .HasOne(cs => cs.Customer)
                .WithMany(c => c.CustomerSIM)
                .HasForeignKey(cs => cs.CustomerId);

            modelBuilder.Entity<CustomerSIM>()
                .HasOne(cs => cs.SIMCard)
                .WithMany(s => s.CustomerSIM)
                .HasForeignKey(cs => cs.SIMCardId);
        }






    }
}
