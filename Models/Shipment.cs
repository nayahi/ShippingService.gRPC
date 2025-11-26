using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShippingService.gRPC.Models
{
    public class Shipment
    {
        [Key]
        public int ShipmentId { get; set; }
        [Required]
        public int OrderId { get; set; }
        [Required]
        public int UserId { get; set; }
        [Required]
        [MaxLength(50)]
        public string TrackingNumber { get; set; } = string.Empty;
        [Required]
        [MaxLength(500)]
        public string ShippingAddress { get; set; } = string.Empty;
        [Required]
        [MaxLength(100)]
        public string City { get; set; } = string.Empty;
        [MaxLength(100)]
        public string State { get; set; } = string.Empty;
        [Required]
        [MaxLength(20)]
        public string ZipCode { get; set; } = string.Empty;
        [Required]
        [MaxLength(100)]
        public string Country { get; set; } = "Costa Rica";
        [Required]
        [MaxLength(20)]
        public string PhoneNumber { get; set; } = string.Empty;
        [Required]
        [MaxLength(50)]
        public string ShippingMethod { get; set; } = "Standard";
        [Required]
        [MaxLength(50)]
        public string Carrier { get; set; } = "DHL";
        [Required]
        [MaxLength(50)]
        public string Status { get; set; } = "Pending";
        [MaxLength(200)]
        public string? CurrentLocation { get; set; }
        public DateTime? EstimatedDelivery { get; set; }
        public DateTime? ActualDelivery { get; set; }
        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ShippedAt { get; set; }
        [MaxLength(500)]
        public string? CancellationReason { get; set; }
    }

    public static class ShipmentStatus
    {
        public const string Pending = "Pending";
        public const string InTransit = "InTransit";
        public const string OutForDelivery = "OutForDelivery";
        public const string Delivered = "Delivered";
        public const string Cancelled = "Cancelled";
    }

    public static class ShippingMethod
    {
        public const string Standard = "Standard";
        public const string Express = "Express";
        public const string Overnight = "Overnight";
    }
}
