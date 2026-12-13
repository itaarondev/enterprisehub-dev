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

// la configuración antiforgery va en Api y no en Infrastructure: CSRF es un asunto exclusivamente HTTP; Infrastructure no necesita saber nada de él
builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "X-XSRF-TOKEN"; // Asp .net core Cuando busques el token antiforgery para validarlo, búscalo en la cabecera que se llama X-XSRF-TOKEN
    // El prefijo __Host- es un estándar de seguridad que obliga al navegador a ser extremadamente estricto con esa cookie (solo por HTTPS, sin dominio padre, etc.)
    options.Cookie.Name = "__Host-EnterpriseHub.Antiforgery"; // ASP.NET Core necesita guardar una cookie en el navegador del usuario. útil para verla en Chrome DevTools
    options.Cookie.Path = "/"; // Le dice al navegador que esta cookie debe enviarse en todas las rutas de tu API
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always; // La cookie antiforgery solo se enviará si la conexión es HTTPS
    options.Cookie.SameSite = SameSiteMode.Strict; // No envíes esta cookie si la petición viene de un sitio externo
});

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

//AntiforgeryFilter El filtro del grupo exterior se ejecuta antes que el ValidationFilter de cada endpoint. Así se rechaza una petición forjada antes de validar su cuerpo.
var api = app.MapGroup("/api").AddEndpointFilter<AntiforgeryFilter>();
api.MapShipmentEndpoints(); // ValidationFilter

app.Run();
