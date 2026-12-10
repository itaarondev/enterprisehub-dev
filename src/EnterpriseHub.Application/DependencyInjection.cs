using EnterpriseHub.Application.Features.Shipments;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace EnterpriseHub.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

            services.AddScoped<CreateShipmentHandler>();

            return services;
        }
    }
}
