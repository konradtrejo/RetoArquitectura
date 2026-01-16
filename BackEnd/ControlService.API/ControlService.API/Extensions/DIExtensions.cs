using Control.Application.Interfaces;
using Control.Infrastructure.Messaging;
using Control.Infrastructure.Persistence;
using Control.Infrastructure.Storage;

namespace ControlService.API.Extensions
{
    public static class DIExtensions
    {
        public static IServiceCollection Addconfigurations (this IServiceCollection services)
        {
            services.AddScoped<ICargaArchivoRepository, CargaArchivoRepository>();
           // services.AddScoped<IMessagePublisher, RabbitMqPublisher>();
            services.AddHttpClient<IFileStorage, SeaweedFsStorage>();

            return services;
        } 
    }
}
