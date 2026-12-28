using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PowerGridApp.Components;
using PowerGridApp.Components.ViewModels;

namespace PowerGridApp.Dal
{
    public class PowerGridIdtyDbContext : IdentityDbContext<Users>
    {
        public PowerGridIdtyDbContext(DbContextOptions<PowerGridIdtyDbContext> options):base(options)
        {

        }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
           
        }
       
        //public DbSet<PowerGridApp.Components.ViewModels.RegisterViewModel> RegisterViewModel { get; set; } = default!;
        public DbSet<Slider> sliders { get; set; }



        // Smart Power Grid domain entities
        public DbSet<Consumer> Consumers { get; set; } = default!;
        public DbSet<Meter> Meters { get; set; } = default!;
        public DbSet<MeterReading> MeterReadings { get; set; } = default!;
        public DbSet<Bill> Bills { get; set; } = default!;
        public DbSet<Outage> Outages { get; set; } = default!;
        public DbSet<Payment> Payments { get; set; } = default!;
        public DbSet<ComplianceReport> ComplianceReports { get; set; } = default!;
    }
}
