using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TailorTrackV.Models;


namespace TailorTrackV.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<ClientProfile> ClientProfiles { get; set; }

        public DbSet<Appointment> Appointments { get; set; }

        public DbSet<MeasurementCard> MeasurementCards { get; set; }

        public DbSet<TailoringOrder> TailoringOrders { get; set; }

        public DbSet<Notification> Notifications { get; set; }

        public DbSet<AuditTrail> AuditTrails { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // ClientProfile → Appointments
            builder.Entity<Appointment>()
                .HasOne(a => a.ClientProfile)
                .WithMany(c => c.Appointments)
                .HasForeignKey(a => a.ClientProfileId)
                .OnDelete(DeleteBehavior.Restrict);

            // ClientProfile → MeasurementCards
            builder.Entity<MeasurementCard>()
                .HasOne(m => m.ClientProfile)
                .WithMany(c => c.MeasurementCards)
                .HasForeignKey(m => m.ClientProfileId)
                .OnDelete(DeleteBehavior.Restrict);

            // ClientProfile → TailoringOrders
            builder.Entity<TailoringOrder>()
                .HasOne(o => o.ClientProfile)
                .WithMany(c => c.TailoringOrders)
                .HasForeignKey(o => o.ClientProfileId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<MeasurementCard>()
    .Property(m => m.Chest)
    .HasPrecision(18, 2);

            builder.Entity<MeasurementCard>()
                .Property(m => m.Waist)
                .HasPrecision(18, 2);

            builder.Entity<MeasurementCard>()
                .Property(m => m.Hips)
                .HasPrecision(18, 2);

            builder.Entity<MeasurementCard>()
                .Property(m => m.Shoulder)
                .HasPrecision(18, 2);

            builder.Entity<MeasurementCard>()
                .Property(m => m.Sleeve)
                .HasPrecision(18, 2);

            builder.Entity<MeasurementCard>()
                .Property(m => m.Inseam)
                .HasPrecision(18, 2);

            builder.Entity<MeasurementCard>()
                .Property(m => m.Neck)
                .HasPrecision(18, 2);

            builder.Entity<TailoringOrder>()
                .Property(t => t.Price)
                .HasPrecision(18, 2);
        }
    }
}
