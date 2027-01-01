using EnterpriseHub.Api.Common;
using EnterpriseHub.Api.Features.Auth;
using EnterpriseHub.Api.Features.Shipments;
using EnterpriseHub.Application;
using EnterpriseHub.Application.Abstractions.Identity;
using EnterpriseHub.Infrastructure;
using EnterpriseHub.Infrastructure.Persistence;
using EnterpriseHub.Infrastructure.Persistence.Seeding;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.OpenTelemetry;
using Scalar.AspNetCore;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// Telemetría solo en Production (regla del curso). La cadena de conexión llega por la variable de entorno
// APPLICATIONINSIGHTS_CONNECTION_STRING (App Setting en Azure): nunca en el código ni en appsettings.
if (builder.Environment.IsProduction())
{
    builder.UseMicrosoftOpenTelemetry(options =>
    {
        options.Exporters = ExportTarget.AzureMonitor;
    });
}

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

// registra los mismos servicios que AddAuthorization() y además permite declarar políticas de forma fluida
builder.Services.AddAuthorizationBuilder()
    .AddPolicy(AuthorizationPolicies.AdminOnly, policy => policy.RequireRole(Roles.Admin));

// la primera barrera contra ataques de fuerza bruta
builder.Services.AddRateLimiter(options =>
{
    // Cuando un cliente excede el límite, en lugar de devolver un error genérico, el servidor responde con 429 Too Many Requests
    // Es el código HTTP estándar para indicar "has hecho demasiadas peticiones, espera un poco"
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    // GetFixedWindowLimiter Es el algoritmo más simple: cuenta las peticiones en un bloque de tiempo fijo.
    // partitionKey: La clave de partición es la dirección IP del cliente (RemoteIpAddress). Esto significa que el límite se aplica por IP, no de forma global
    // PermitLimit = 5: Permite un máximo de 5 peticiones por ventana.
    options.AddPolicy(RateLimitPolicies.Login, httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 5,// Permite un máximo de 5 peticiones por ventana.
                Window = TimeSpan.FromMinutes(1), // La ventana dura 1 minuto. Es decir: máximo 5 intentos de login por minuto por IP.
                QueueLimit = 0 // Si se excede el límite, no se pone en cola la petición; se rechaza inmediatamente con 429.
            }));
});

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddSingleton(TimeProvider.System);

// App Service termina el TLS y reenvía la petición por http: el esquema y la IP real viajan en X-Forwarded-Proto y X-Forwarded-For.
// Sin esto, antiforgery y cookies __Host- verían http, y el rate limiting vería la IP del balanceador de Azure para todos los clientes.
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;

    // App Service no tiene un rango de IP universal para su balanceador (lo dice la documentación de Microsoft): solo se confía
    // en la IP exacta que reporta HttpContext.Connection.RemoteIpAddress. Va en configuración (App Setting
    // ForwardedHeaders__KnownProxies__0) para poder corregirla sin redesplegar. Sin valor, solo se confía en loopback (el valor por defecto).
    var knownProxies = builder.Configuration.GetSection("ForwardedHeaders:KnownProxies").Get<string[]>() ?? [];
    foreach (var proxy in knownProxies)
    {
        options.KnownProxies.Add(System.Net.IPAddress.Parse(proxy));
    }
});

// "ready" etiqueta la comprobación de SQL: así /health/ready la ejecuta y /health/live no.
builder.Services.AddHealthChecks().AddDbContextCheck<AppDbContext>("sql", tags: ["ready"]); // abre una conexión con el contexto y comprueba que la base de datos responde
builder.Services.AddOpenApi();

// Configura el serializador JSON de la API para que los enum se envíen y reciban como texto
builder.Services.ConfigureHttpJsonOptions(options => options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

var app = builder.Build();

// Siembra manual de roles y usuarios (una sola vez, desde tu PC): dotnet run -- --seed-users
// Termina antes de configurar el pipeline HTTP: no arranca el servidor ni toca el seeder de Development.
if (args.Contains("--seed-users"))
{
    await IdentityDataSeeder.SeedAsync(app.Services);
    return;
}

// Primer middleware: todo lo que sigue (antiforgery, rate limiting) debe ver el esquema y la IP reales.
app.UseForwardedHeaders();

app.UseExceptionHandler();

// antes de UseAuthentication: los archivos estáticos son públicos y se sirven sin pasar por la autenticación.
app.UseStaticFiles();

app.UseAuthentication();
app.UseMiddleware<OrganizationTelemetryMiddleware>(); // después de autenticar (ya conoce al usuario) y antes de autorizar: las respuestas 403 también llevan la etiqueta
app.UseAuthorization();
app.UseRateLimiter(); // Activa el middleware de Rate Limiting

if (app.Environment.IsDevelopment())
{
    await DevelopmentDataSeeder.SeedAsync(app.Services);

    app.MapOpenApi();
    app.MapScalarApiReference();

    // TEMPORAL: bórralo después de la prueba del paso 10.5
    //app.MapGet("/debug/boom", () =>
    //{
    //    throw new InvalidOperationException("Fallo de prueba.");
    //});
}

// live: el proceso responde. Sin comprobaciones (Predicate = _ => false): no toca la base de datos.
app.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = _ => false });

// ready: ejecuta solo las comprobaciones etiquetadas "ready" (SQL). Si falla, responde 503.
app.MapHealthChecks("/health/ready", new HealthCheckOptions { Predicate = check => check.Tags.Contains("ready") });

//AntiforgeryFilter El filtro del grupo exterior se ejecuta antes que el ValidationFilter de cada endpoint. Así se rechaza una petición forjada antes de validar su cuerpo.
var api = app.MapGroup("/api").AddEndpointFilter<AntiforgeryFilter>();
api.MapAuthEndpoints();
api.MapShipmentEndpoints(); // ValidationFilter

app.MapGet("/debug/boom", () =>
{
    throw new InvalidOperationException("Fallo de prueba.");
});

app.Run();
