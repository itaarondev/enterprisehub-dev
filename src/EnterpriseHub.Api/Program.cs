using EnterpriseHub.Api.Features.Shipments;
using EnterpriseHub.Application;
using EnterpriseHub.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

if (builder.Environment.IsDevelopment())
{
    builder.Services.AddDevelopmentCurrentUser();
}

builder.Services.AddProblemDetails();
builder.Services.AddSingleton(TimeProvider.System);

var app = builder.Build();

app.MapGet("/", () => "Hello World!");
app.MapShipmentEndpoints();

app.Run();
