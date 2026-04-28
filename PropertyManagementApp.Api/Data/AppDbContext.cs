using Microsoft.EntityFrameworkCore;
using PropertyManagementApp.Api.Models;

namespace PropertyManagementApp.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Tenant> Tenants { get; set; }
        public DbSet<Property> Properties { get; set; }
        public DbSet<RentSchedule> RentSchedules { get; set; }
        public DbSet<RentPayment> RentPayments { get; set; }
        public DbSet<CommunicationLog> CommunicationLogs { get; set; }
        public DbSet<LateFeePolicy> LateFeePolicies { get; set; }
        public DbSet<MaintenanceProject> MaintenanceProjects { get; set; }
        public DbSet<WorkLog> WorkLogs { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<InvoiceLineItem> InvoiceLineItems { get; set; }
        public DbSet<EvictionCase> EvictionCases { get; set; }
        public DbSet<EvictionStep> EvictionSteps { get; set; }
        public DbSet<EvictionNotice> EvictionNotices { get; set; }
        public DbSet<EvictionTemplate> EvictionTemplates { get; set; }
        public DbSet<User> Users { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<EvictionCase>()
                .HasOne(e => e.Tenant)
                .WithMany()
                .HasForeignKey(e => e.TenantId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<EvictionCase>()
                .HasOne(e => e.Property)
                .WithMany()
                .HasForeignKey(e => e.PropertyId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Invoice>()
                .HasOne(e => e.Tenant)
                .WithMany()
                .HasForeignKey(e => e.TenantId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Invoice>()
                .HasOne(e => e.Property)
                .WithMany()
                .HasForeignKey(e => e.PropertyId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RentSchedule>()
                .HasOne(e => e.Tenant)
                .WithMany()
                .HasForeignKey(e => e.TenantId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RentPayment>()
                .HasOne(e => e.Tenant)
                .WithMany()
                .HasForeignKey(e => e.TenantId)
                .OnDelete(DeleteBehavior.Restrict);

        }

    }
}