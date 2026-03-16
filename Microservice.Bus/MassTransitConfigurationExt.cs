using MassTransit;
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
        public static IServiceCollection AddCommonMassTransitExt(this IServiceCollection services, IConfiguration config)
        {
            services.AddMassTransit(x =>
            {
                x.UsingRabbitMq((context, cfg) =>
                {
                    var rabbitMqOption = (config.GetSection(nameof(BusOption)).Get<BusOption>())!;
                    cfg.Host(new Uri($"rabbitmq://{rabbitMqOption.HostAddress}:{rabbitMqOption.Port}"), h =>
                                  {
                                      h.Username(rabbitMqOption.Username);
                                      h.Password(rabbitMqOption.Password);
                                  });
                });
            });
            return services;
        }
    }
}
