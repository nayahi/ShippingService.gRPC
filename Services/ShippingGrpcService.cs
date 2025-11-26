using ECommerceGRPC.ShippingService;
using FluentValidation;
using global::ShippingService.gRPC.Data;
using global::ShippingService.gRPC.Mappers;
using global::ShippingService.gRPC.Models;
using Grpc.Core;
using Microsoft.EntityFrameworkCore;

namespace ShippingService.gRPC.Services
{
    public class ShippingGrpcService : ECommerceGRPC.ShippingService.ShippingService.ShippingServiceBase
    {
        private readonly ShippingDbContext _context;
        private readonly ILogger<ShippingGrpcService> _logger;
        private readonly IValidator<CreateShipmentRequest> _createValidator;
        private readonly IValidator<GetShipmentStatusRequest> _statusValidator;
        private readonly IValidator<TrackShipmentRequest> _trackValidator;
        private readonly IValidator<CancelShipmentRequest> _cancelValidator;
        private static readonly Random _random = new Random();
        private static readonly string[] Carriers = { "DHL", "FedEx", "UPS", "Correos CR" };

        public ShippingGrpcService(ShippingDbContext context, ILogger<ShippingGrpcService> logger,
            IValidator<CreateShipmentRequest> createValidator, IValidator<GetShipmentStatusRequest> statusValidator,
            IValidator<TrackShipmentRequest> trackValidator, IValidator<CancelShipmentRequest> cancelValidator)
        {
            _context = context; _logger = logger;
            _createValidator = createValidator; _statusValidator = statusValidator;
            _trackValidator = trackValidator; _cancelValidator = cancelValidator;
        }

        public override async Task<ShipmentResponse> CreateShipment(CreateShipmentRequest request, ServerCallContext context)
        {
            _logger.LogInformation("Creando envío para Order {OrderId}", request.OrderId);
            var validationResult = await _createValidator.ValidateAsync(request);
            if (!validationResult.IsValid) throw new RpcException(new Status(StatusCode.InvalidArgument, string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage))));

            try
            {
                var shipment = ShippingMapper.ToShipmentEntity(request);
                shipment.TrackingNumber = $"TRACK-{Carriers[_random.Next(Carriers.Length)]}-{DateTime.UtcNow:yyyyMMdd}-{_random.Next(1000, 9999)}";
                shipment.Carrier = Carriers[_random.Next(Carriers.Length)];
                var daysToDeliver = shipment.ShippingMethod switch { ShippingMethod.Overnight => 1, ShippingMethod.Express => 2, _ => 5 };
                shipment.EstimatedDelivery = DateTime.UtcNow.AddDays(daysToDeliver);
                await _context.Shipments.AddAsync(shipment);
                await _context.SaveChangesAsync();
                _logger.LogInformation("✓ Envío creado - Shipment {ShipmentId}, Tracking: {Tracking}", shipment.ShipmentId, shipment.TrackingNumber);
                return ShippingMapper.ToShipmentResponse(shipment);
            }
            catch (Exception ex) { _logger.LogError(ex, "Error al crear envío"); throw new RpcException(new Status(StatusCode.Internal, $"Error: {ex.Message}")); }
        }

        public override async Task<ShipmentResponse> GetShipmentStatus(GetShipmentStatusRequest request, ServerCallContext context)
        {
            var shipment = await _context.Shipments.AsNoTracking().FirstOrDefaultAsync(s => s.ShipmentId == request.ShipmentId);
            if (shipment == null) throw new RpcException(new Status(StatusCode.NotFound, $"Shipment {request.ShipmentId} not found"));
            return ShippingMapper.ToShipmentResponse(shipment);
        }

        public override async Task<ShipmentResponse> TrackShipment(TrackShipmentRequest request, ServerCallContext context)
        {
            var shipment = await _context.Shipments.AsNoTracking().FirstOrDefaultAsync(s => s.TrackingNumber == request.TrackingNumber);
            if (shipment == null) throw new RpcException(new Status(StatusCode.NotFound, $"Tracking {request.TrackingNumber} not found"));
            return ShippingMapper.ToShipmentResponse(shipment);
        }

        public override async Task<ShipmentResponse> CancelShipment(CancelShipmentRequest request, ServerCallContext context)
        {
            var shipment = await _context.Shipments.FirstOrDefaultAsync(s => s.ShipmentId == request.ShipmentId);
            if (shipment == null) throw new RpcException(new Status(StatusCode.NotFound, $"Shipment not found"));
            if (shipment.Status != ShipmentStatus.Pending && shipment.Status != ShipmentStatus.InTransit)
                throw new RpcException(new Status(StatusCode.FailedPrecondition, $"Cannot cancel. Status: {shipment.Status}"));

            shipment.Status = ShipmentStatus.Cancelled;
            shipment.CancellationReason = request.Reason;
            _context.Shipments.Update(shipment);
            await _context.SaveChangesAsync();
            _logger.LogInformation("✓ Envío cancelado - Shipment {ShipmentId}", request.ShipmentId);
            return ShippingMapper.ToShipmentResponse(shipment);
        }

        public override async Task<ShipmentHistoryResponse> GetShipmentHistory(GetShipmentHistoryRequest request, ServerCallContext context)
        {
            var shipments = await _context.Shipments.AsNoTracking().Where(s => s.OrderId == request.OrderId).OrderByDescending(s => s.CreatedAt).ToListAsync();
            var response = new ShipmentHistoryResponse { TotalCount = shipments.Count };
            foreach (var shipment in shipments) response.Shipments.Add(ShippingMapper.ToShipmentResponse(shipment));
            return response;
        }

        public override async Task<ShipmentResponse> UpdateShipmentLocation(UpdateShipmentLocationRequest request, ServerCallContext context)
        {
            var shipment = await _context.Shipments.FirstOrDefaultAsync(s => s.ShipmentId == request.ShipmentId);
            if (shipment == null) throw new RpcException(new Status(StatusCode.NotFound, "Shipment not found"));

            shipment.CurrentLocation = request.CurrentLocation;
            shipment.Status = request.Status;
            if (request.Status == ShipmentStatus.Delivered) shipment.ActualDelivery = DateTime.UtcNow;
            else if (request.Status == ShipmentStatus.InTransit && !shipment.ShippedAt.HasValue) shipment.ShippedAt = DateTime.UtcNow;

            _context.Shipments.Update(shipment);
            await _context.SaveChangesAsync();
            _logger.LogInformation("✓ Ubicación actualizada - Shipment {ShipmentId}", request.ShipmentId);
            return ShippingMapper.ToShipmentResponse(shipment);
        }
    }
}
