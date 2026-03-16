using MassTransit;
using Microservice.Discount.Consumers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Microservice.Bus
{
    public static class MassTransitConfigurationExt
    {
        public static IServiceCollection AddMassTransitExt(this IServiceCollection services, IConfiguration config)
        {
            services.AddMassTransit(x =>
            {
                x.AddConsumer<OrderCreatedEventConsumer>();
                x.UsingRabbitMq((context, cfg) =>
                {
                    var rabbitMqOption = (config.GetSection(nameof(BusOption)).Get<BusOption>())!;
                    cfg.Host(new Uri($"rabbitmq://{rabbitMqOption.HostAddress}:{rabbitMqOption.Port}"), h =>
                                  {
                        h.Username(rabbitMqOption.Username);
                        h.Password(rabbitMqOption.Password);
                    });
                    cfg.ReceiveEndpoint("discountMicroservice-OrderCreatedQueue", a =>
                    {
                        a.ConfigureConsumer<OrderCreatedEventConsumer>(context);
                    });
                });
            });
            return services;
        }
    }
}
