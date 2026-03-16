using MassTransit;
using Microservice.Bus;
using Microservice.File.Consumers;

namespace Microservice.File
{
    public static class MassTransitConfigurationExt
    {
        public static IServiceCollection AddMassTransitExt(this IServiceCollection services, IConfiguration config)
        {
            services.AddMassTransit(x =>
            {
                x.AddConsumer<UploadCourseFileCommandConsumer>();
                x.UsingRabbitMq((context, cfg) =>
                {
                    var rabbitMqOption = (config.GetSection(nameof(BusOption)).Get<BusOption>())!;
                    cfg.Host(new Uri($"rabbitmq://{rabbitMqOption.HostAddress}:{rabbitMqOption.Port}"), h =>
                    {
                        h.Username(rabbitMqOption.Username);
                        h.Password(rabbitMqOption.Password);
                    });
                    cfg.ReceiveEndpoint("fileMicroserviceUploadCourseFileQueue", a =>
                    {
                        a.ConfigureConsumer<UploadCourseFileCommandConsumer>(context);
                    });
                });
            });
            return services;
        }
    }
}
