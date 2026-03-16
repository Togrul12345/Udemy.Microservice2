using Microsoft.Extensions.Options;

namespace Microservice.Discount.Options
{
    public static class OptExt
    {
        public static IServiceCollection AddService(this IServiceCollection services)
        {
            services.AddOptions<MongoOption>().BindConfiguration(nameof(MongoOption)).ValidateDataAnnotations().ValidateOnStart();
            services.AddSingleton(a => a.GetRequiredService<IOptions<MongoOption>>().Value);
            return services;
          
        }
    }
}
