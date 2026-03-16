using Microservice.Bus;
using Microservice.Catalog.Consumers;

namespace Microservice.Catalog
{
    public static class MassTransitConfigurationExt
    {
        public static IServiceCollection AddMassTransitExt(this IServiceCollection services, IConfiguration config)
        {
            services.AddMassTransit(x =>
            {
                x.AddConsumer<UploadCourseImgEventConsumer>();
                x.UsingRabbitMq((context, cfg) =>
                {
                    var rabbitMqOption = (config.GetSection(nameof(BusOption)).Get<BusOption>())!;
                    cfg.Host(new Uri($"rabbitmq://{rabbitMqOption.HostAddress}:{rabbitMqOption.Port}"), h =>
                    {
                        h.Username(rabbitMqOption.Username);
                        h.Password(rabbitMqOption.Password);
                    });
                    cfg.ReceiveEndpoint("fileMicroserviceUploadedCourseFileQueue", a =>
                    {
                        a.ConfigureConsumer<UploadCourseImgEventConsumer>(context);
                    });
                });
            });
            return services;
        }
    }
}
