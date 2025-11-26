using FluentValidation;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using PaymentService.gRPC.Data;
using Serilog;
using ShippingService.gRPC.Data;
using ShippingService.gRPC.Services;
using ShippingService.gRPC.Validators;

Log.Logger = new LoggerConfiguration().WriteTo.Console().CreateLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.Host.UseSerilog();

    builder.Services.AddDbContext<ShippingDbContext>(options =>
        options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"),
            sqlOptions => sqlOptions.EnableRetryOnFailure(5, TimeSpan.FromSeconds(30), null)));

    // Configurar MassTransit con RabbitMQ
    builder.Services.AddMassTransit(x =>
    {
        x.UsingRabbitMq((context, cfg) =>
        {
            // Leer configuración de RabbitMQ
            var rabbitHost = builder.Configuration["RabbitMQ:Host"] ?? "localhost";
            var rabbitUser = builder.Configuration["RabbitMQ:Username"] ?? "admin";
            var rabbitPass = builder.Configuration["RabbitMQ:Password"] ?? "admin123";

            cfg.Host(rabbitHost, "/", h =>
            {
                h.Username(rabbitUser);
                h.Password(rabbitPass);
            });

            cfg.ConfigureEndpoints(context);
        });
    });

    builder.Services.AddValidatorsFromAssemblyContaining<CreateShipmentRequestValidator>();
    builder.Services.AddGrpc(options => { options.EnableDetailedErrors = true; options.MaxReceiveMessageSize = 4 * 1024 * 1024; });

    // Configurar reflexión de gRPC para herramientas de desarrollo
    if (builder.Environment.IsDevelopment())
    {
        builder.Services.AddGrpcReflection();
    }

    builder.Services.AddCors(options => { options.AddPolicy("AllowAll", b => b.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader().WithExposedHeaders("Grpc-Status", "Grpc-Message")); });

    var app = builder.Build();

    using (var scope = app.Services.CreateScope())
    {
        try
        {
            var context = scope.ServiceProvider.GetRequiredService<ShippingDbContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
            await DbInitializer.InitializeAsync(context, logger);
        }
        catch (Exception ex) { app.Logger.LogError(ex, "Error durante inicialización"); }
    }

    // Configurar pipeline HTTP
    if (app.Environment.IsDevelopment())
    {
        app.MapGrpcReflectionService();
    }

    app.UseCors("AllowAll");
    app.UseRouting();
    app.MapGrpcService<ShippingGrpcService>();
    app.MapGet("/", () => "ShippingService gRPC - Puerto 7006");
    app.MapGet("/health", async (ShippingDbContext dbContext) =>
    {
        try
        {
            await dbContext.Database.CanConnectAsync();
            return Results.Ok(new { status = "Healthy", service = "ShippingService.gRPC", timestamp = DateTime.UtcNow, database = "Connected" });
        }
        catch (Exception ex) { return Results.Problem(detail: ex.Message, statusCode: 503); }
    });

    app.Logger.LogInformation("╔═══════════════════════════════════════════════════════════╗");
    app.Logger.LogInformation("║         ShippingService.gRPC INICIADO                     ║");
    app.Logger.LogInformation("╚═══════════════════════════════════════════════════════════╝");
    app.Logger.LogInformation("🚀 Servicio escuchando en puerto 7006");
    app.Logger.LogInformation("📊 Base de datos: ShippingDb");
    app.Logger.LogInformation("");

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "La aplicación falló al iniciar");
}
finally
{
    Log.CloseAndFlush();
}