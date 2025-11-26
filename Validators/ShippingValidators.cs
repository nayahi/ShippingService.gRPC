using FluentValidation;
using ECommerceGRPC.ShippingService;

namespace ShippingService.gRPC.Validators
{
    public class CreateShipmentRequestValidator : AbstractValidator<CreateShipmentRequest>
    {
        public CreateShipmentRequestValidator()
        {
            RuleFor(x => x.OrderId).GreaterThan(0).WithMessage("Order ID debe ser mayor a 0");
            RuleFor(x => x.UserId).GreaterThan(0).WithMessage("User ID debe ser mayor a 0");
            RuleFor(x => x.ShippingAddress).NotEmpty().MaximumLength(500);
            RuleFor(x => x.City).NotEmpty().MaximumLength(100);
            RuleFor(x => x.ZipCode).NotEmpty().MaximumLength(20);
            RuleFor(x => x.Country).NotEmpty().MaximumLength(100);
            RuleFor(x => x.PhoneNumber).NotEmpty().Matches(@"^\+\d{10,15}$");
            RuleFor(x => x.ShippingMethod).NotEmpty().Must(x => new[] { "Standard", "Express", "Overnight" }.Contains(x));
        }
    }

    public class GetShipmentStatusRequestValidator : AbstractValidator<GetShipmentStatusRequest>
    {
        public GetShipmentStatusRequestValidator()
        {
            RuleFor(x => x.ShipmentId).GreaterThan(0);
        }
    }

    public class TrackShipmentRequestValidator : AbstractValidator<TrackShipmentRequest>
    {
        public TrackShipmentRequestValidator()
        {
            RuleFor(x => x.TrackingNumber).NotEmpty().MaximumLength(50);
        }
    }

    public class CancelShipmentRequestValidator : AbstractValidator<CancelShipmentRequest>
    {
        public CancelShipmentRequestValidator()
        {
            RuleFor(x => x.ShipmentId).GreaterThan(0);
            RuleFor(x => x.Reason).NotEmpty().MaximumLength(500);
        }
    }
}
