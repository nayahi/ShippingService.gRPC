using Microsoft.EntityFrameworkCore;
using ShippingService.gRPC.Data;
using ShippingService.gRPC.Models;

namespace PaymentService.gRPC.Data
{
    /// <summary>
    /// Inicializador de base de datos con datos de prueba
    /// </summary>
    public static class DbInitializer
    {
        public static async Task InitializeAsync(ShippingDbContext context, ILogger logger)
        {
            try
            {
                // Asegurar que la base de datos esté creada
                logger.LogInformation("Verificando existencia de base de datos...");
                await context.Database.EnsureCreatedAsync();

                // Aplicar migraciones pendientes
                if (context.Database.GetPendingMigrations().Any())
                {
                    logger.LogInformation("Aplicando migraciones pendientes...");
                    await context.Database.MigrateAsync();
                }

                // Verificar si ya existen productos
                if (await context.Shipments.AnyAsync())
                {
                    logger.LogInformation("Base de datos ya contiene usuarios. Omitiendo inicialización.");
                    return;
                }

                logger.LogInformation("Inicializando datos de prueba para PaymentService...");

                var shipments = new List<Shipment>
                {
                    new Shipment
                    {
                        OrderId = 1, UserId = 2,
                        TrackingNumber = "TRACK-DHL-20241120-001",
                        ShippingAddress = "Calle Principal 123, Barrio Escalante",
                        City = "San José", State = "San José", ZipCode = "10101", Country = "Costa Rica",
                        PhoneNumber = "+50612345678",
                        ShippingMethod = ShippingMethod.Express,
                        Carrier = "DHL",
                        Status = ShipmentStatus.Delivered,
                        CurrentLocation = "Entregado - San José Centro",
                        EstimatedDelivery = DateTime.UtcNow.AddDays(-3),
                        ActualDelivery = DateTime.UtcNow.AddDays(-3).AddHours(2),
                        CreatedAt = DateTime.UtcNow.AddDays(-5),
                        ShippedAt = DateTime.UtcNow.AddDays(-4)
                    },
                    new Shipment
                    {
                        OrderId = 2, UserId = 3,
                        TrackingNumber = "TRACK-FDX-20241123-002",
                        ShippingAddress = "Avenida Central 456, Heredia Centro",
                        City = "Heredia", State = "Heredia", ZipCode = "40101", Country = "Costa Rica",
                        PhoneNumber = "+50687654321",
                        ShippingMethod = ShippingMethod.Standard,
                        Carrier = "FedEx",
                        Status = ShipmentStatus.InTransit,
                        CurrentLocation = "Centro de distribución Heredia",
                        EstimatedDelivery = DateTime.UtcNow.AddDays(1),
                        CreatedAt = DateTime.UtcNow.AddDays(-2),
                        ShippedAt = DateTime.UtcNow.AddDays(-1)
                    },
                    new Shipment
                    {
                        OrderId = 3, UserId = 2,
                        TrackingNumber = "TRACK-DHL-20241125-003",
                        ShippingAddress = "Residencial Los Jardines, Casa 89",
                        City = "Cartago", State = "Cartago", ZipCode = "30101", Country = "Costa Rica",
                        PhoneNumber = "+50612345678",
                        ShippingMethod = ShippingMethod.Standard,
                        Carrier = "DHL",
                        Status = ShipmentStatus.Pending,
                        EstimatedDelivery = DateTime.UtcNow.AddDays(3),
                        CreatedAt = DateTime.UtcNow.AddHours(-2)
                    },
                    new Shipment
                    {
                        OrderId = 5, UserId = 2,
                        TrackingNumber = "TRACK-DHL-20241118-005",
                        ShippingAddress = "Calle Principal 123, Barrio Escalante",
                        City = "San José", State = "San José", ZipCode = "10101", Country = "Costa Rica",
                        PhoneNumber = "+50612345678",
                        ShippingMethod = ShippingMethod.Express,
                        Carrier = "DHL",
                        Status = ShipmentStatus.Cancelled,
                        CurrentLocation = "Cancelado en bodega",
                        CancellationReason = "Customer requested order cancellation",
                        CreatedAt = DateTime.UtcNow.AddDays(-7)
                    },
                    new Shipment
                    {
                        OrderId = 6, UserId = 3,
                        TrackingNumber = "TRACK-UPS-20241122-006",
                        ShippingAddress = "Torre Empresarial, Oficina 501",
                        City = "Escazú", State = "San José", ZipCode = "10201", Country = "Costa Rica",
                        PhoneNumber = "+50687654321",
                        ShippingMethod = ShippingMethod.Overnight,
                        Carrier = "UPS",
                        Status = ShipmentStatus.OutForDelivery,
                        CurrentLocation = "En ruta de entrega - Escazú",
                        EstimatedDelivery = DateTime.UtcNow.AddHours(4),
                        CreatedAt = DateTime.UtcNow.AddDays(-1),
                        ShippedAt = DateTime.UtcNow.AddHours(-6)
                    }
                };

                await context.Shipments.AddRangeAsync(shipments);
                await context.SaveChangesAsync();

                logger.LogInformation("✓ {Count} envíos de prueba creados", shipments.Count);
                logger.LogInformation("  • Envío 1: Entregado (Order 1)");
                logger.LogInformation("  • Envío 2: En tránsito (Order 2)");
                logger.LogInformation("  • Envío 3: Pendiente (Order 3) - PARA PRUEBAS");
                logger.LogInformation("  • Envío 4: Cancelado (Order 5)");
                logger.LogInformation("  • Envío 5: En ruta de entrega (Order 6)");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error al inicializar la base de datos de compras/shippings");
                throw;
            }
        }
    }
}