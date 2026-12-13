using EnterpriseHub.Api.Common;
using EnterpriseHub.Api.Features.Shipments;
using EnterpriseHub.Application;
using EnterpriseHub.Infrastructure;
using EnterpriseHub.Infrastructure.Persistence.Seeding;
using Scalar.AspNetCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

//if (builder.Environment.IsDevelopment())
//{
//    builder.Services.AddDevelopmentCurrentUser();
//}

builder.Services.AddAuthorization();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddOpenApi();

// Configura el serializador JSON de la API para que los enum se envíen y reciban como texto
builder.Services.ConfigureHttpJsonOptions(options => options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

var app = builder.Build();

app.UseExceptionHandler();

app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    await DevelopmentDataSeeder.SeedAsync(app.Services);

    app.MapOpenApi();
    app.MapScalarApiReference();

    // TEMPORAL: bórralo después de la prueba del paso 10.5
    app.MapGet("/debug/boom", () =>
    {
        throw new InvalidOperationException("Fallo de prueba.");
    });
}

app.MapShipmentEndpoints();

app.Run();
