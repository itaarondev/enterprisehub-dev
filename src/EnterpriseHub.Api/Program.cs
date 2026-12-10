using EnterpriseHub.Api.Features.Shipments;
using EnterpriseHub.Application;
using EnterpriseHub.Infrastructure;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

if (builder.Environment.IsDevelopment())
{
    builder.Services.AddDevelopmentCurrentUser();
}

builder.Services.AddProblemDetails();
// Configura el serializador JSON de la API para que los enum se envíen y reciban como texto
builder.Services.ConfigureHttpJsonOptions(options => options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddSingleton(TimeProvider.System);

var app = builder.Build();

app.MapGet("/", () => "Hello World!");
app.MapShipmentEndpoints();

app.Run();
