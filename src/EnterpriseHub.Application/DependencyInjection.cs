using EnterpriseHub.Application.Features.Shipments.CompleteShipmentTask;
using EnterpriseHub.Application.Features.Shipments.CreateShipment;
using EnterpriseHub.Application.Features.Shipments.CreateShipmentTask;
using EnterpriseHub.Application.Features.Shipments.DeleteShipment;
using EnterpriseHub.Application.Features.Shipments.GetShipmentById;
using EnterpriseHub.Application.Features.Shipments.GetShipments;
using EnterpriseHub.Application.Features.Shipments.UpdateShipmentStatus;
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
            services.AddScoped<GetShipmentByIdHandler>();
            services.AddScoped<GetShipmentsHandler>();
            services.AddScoped<UpdateShipmentStatusHandler>();
            services.AddScoped<DeleteShipmentHandler>();
            services.AddScoped<CreateShipmentTaskHandler>();
            services.AddScoped<CompleteShipmentTaskHandler>();

            return services;
        }
    }
}
