using Microsoft.Extensions.Options;
using System.Runtime.CompilerServices;
using UdemyMicroservice.Web.Options;

namespace UdemyMicroservice.Web.Extensions
{
    public static class OptionExtension
    {
        public static IServiceCollection AddOptionsExt(this IServiceCollection services)
        {
            services.AddOptions<IdentityOption>().BindConfiguration(nameof(IdentityOption)).ValidateDataAnnotations().ValidateOnStart();
            services.AddSingleton(resolver => resolver.GetRequiredService<IOptions<IdentityOption>>().Value);
            return services;
        }
    }
}
