using ECommerceGRPC.ShippingService;
using global::ShippingService.gRPC.Models;

namespace ShippingService.gRPC.Mappers
{
    public static class ShippingMapper
    {
        public static ShipmentResponse ToShipmentResponse(Shipment shipment)
        {
            var response = new ShipmentResponse
            {
                ShipmentId = shipment.ShipmentId,
                OrderId = shipment.OrderId,
                UserId = shipment.UserId,
                TrackingNumber = shipment.TrackingNumber,
                ShippingAddress = shipment.ShippingAddress,
                City = shipment.City,
                State = shipment.State ?? "",
                ZipCode = shipment.ZipCode,
                Country = shipment.Country,
                PhoneNumber = shipment.PhoneNumber,
                ShippingMethod = shipment.ShippingMethod,
                Status = shipment.Status,
                CurrentLocation = shipment.CurrentLocation ?? "",
                Carrier = shipment.Carrier,
                CreatedAt = shipment.CreatedAt.ToString("yyyy-MM-ddTHH:mm:ss.fffZ")
            };

            if (shipment.EstimatedDelivery.HasValue)
                response.EstimatedDelivery = shipment.EstimatedDelivery.Value.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");
            if (shipment.ActualDelivery.HasValue)
                response.ActualDelivery = shipment.ActualDelivery.Value.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");
            if (shipment.ShippedAt.HasValue)
                response.ShippedAt = shipment.ShippedAt.Value.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");

            return response;
        }

        public static Shipment ToShipmentEntity(CreateShipmentRequest request)
        {
            return new Shipment
            {
                OrderId = request.OrderId,
                UserId = request.UserId,
                ShippingAddress = request.ShippingAddress,
                City = request.City,
                State = request.State,
                ZipCode = request.ZipCode,
                Country = request.Country,
                PhoneNumber = request.PhoneNumber,
                ShippingMethod = request.ShippingMethod,
                Status = ShipmentStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };
        }
    }
}
