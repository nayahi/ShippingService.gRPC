3. ShippingService.gRPC - Puerto 7006
Base de datos: ShippingDb
Funcionalidad:

Creación de envíos con dirección completa
Tracking de paquetes
Actualización de ubicación en tránsito
Cancelación de envíos
Métodos: Standard, Express, Overnight

Métodos gRPC:

CreateShipment: Crear nuevo envío
GetShipmentStatus: Consultar estado
TrackShipment: Rastrear por tracking number
CancelShipment: Cancelar envío pendiente
GetShipmentHistory: Historial por orden
UpdateShipmentLocation: Actualizar ubicación (interno)

Estados del envío:

Pending, InTransit, OutForDelivery, Delivered, Cancelled

Datos de prueba:

5 envíos pre-cargados en diferentes estados

# Crear envío
grpcurl -plaintext -d '{
  "order_id": 10,
  "user_id": 2,
  "shipping_address": "Calle 5, Heredia",
  "city": "Heredia",
  "country": "Costa Rica",
  "zip_code": "40101",
  "phone_number": "+50612345678",
  "shipping_method": "Standard"
}' localhost:7006 shippingservice.ShippingService/CreateShipment

# Tracking
grpcurl -plaintext -d '{"tracking_number": "TRACK123456"}' localhost:7006 shippingservice.ShippingService/TrackShipment

---------------
ShippingService.gRPC:

CreateShipment(orderId, address) → Shipment creado
GetShipmentStatus(shipmentId) → Pending/InTransit/Delivered/Cancelled
TrackShipment(trackingNumber) → Location updates
CancelShipment(shipmentId) → Success/Failure

---------------
Health Checks
ShippingService: http://localhost:7006/health