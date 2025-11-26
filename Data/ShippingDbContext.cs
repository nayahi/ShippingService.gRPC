using global::ShippingService.gRPC.Models;
using Microsoft.EntityFrameworkCore;

namespace ShippingService.gRPC.Data
{
    public class ShippingDbContext : DbContext
    {
        public ShippingDbContext(DbContextOptions<ShippingDbContext> options) : base(options) { }

        public DbSet<Shipment> Shipments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Shipment>(entity =>
            {
                entity.ToTable("Shipments");
                entity.HasKey(e => e.ShipmentId);
                entity.Property(e => e.ShipmentId).ValueGeneratedOnAdd();
                entity.Property(e => e.TrackingNumber).HasMaxLength(50).IsRequired();
                entity.Property(e => e.ShippingAddress).HasMaxLength(500).IsRequired();
                entity.Property(e => e.City).HasMaxLength(100).IsRequired();
                entity.Property(e => e.State).HasMaxLength(100);
                entity.Property(e => e.ZipCode).HasMaxLength(20).IsRequired();
                entity.Property(e => e.Country).HasMaxLength(100).IsRequired().HasDefaultValue("Costa Rica");
                entity.Property(e => e.PhoneNumber).HasMaxLength(20).IsRequired();
                entity.Property(e => e.ShippingMethod).HasMaxLength(50).IsRequired().HasDefaultValue("Standard");
                entity.Property(e => e.Carrier).HasMaxLength(50).IsRequired().HasDefaultValue("DHL");
                entity.Property(e => e.Status).HasMaxLength(50).IsRequired().HasDefaultValue("Pending");
                entity.Property(e => e.CurrentLocation).HasMaxLength(200);
                entity.Property(e => e.CreatedAt).IsRequired().HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.CancellationReason).HasMaxLength(500);

                entity.HasIndex(e => e.OrderId).HasDatabaseName("IX_Shipments_OrderId");
                entity.HasIndex(e => e.UserId).HasDatabaseName("IX_Shipments_UserId");
                entity.HasIndex(e => e.TrackingNumber).HasDatabaseName("IX_Shipments_TrackingNumber");
                entity.HasIndex(e => e.Status).HasDatabaseName("IX_Shipments_Status");
            });
        }
    }
}
