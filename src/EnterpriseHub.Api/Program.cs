using EnterpriseHub.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);

if (builder.Environment.IsDevelopment())
{
    builder.Services.AddDevelopmentCurrentUser();
}

var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.Run();
