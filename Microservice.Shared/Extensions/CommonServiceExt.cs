using FluentValidation;
using FluentValidation.AspNetCore;
using MediatR;
using Microservice.Shared.Services;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Microservice.Shared.Extensions
{
    public static class CommonServiceExt
    {
        public static IServiceCollection CreateCommonServiceExt(this IServiceCollection services, Type assembly)
        {
            services.AddHttpContextAccessor();
            services.AddMediatR(a => a.RegisterServicesFromAssemblyContaining(assembly));
            services.AddFluentValidationAutoValidation();
            services.AddValidatorsFromAssemblyContaining(assembly);
            services.AddAutoMapper(assembly);
            services.AddScoped<IIdentityService, IdentityService>();
            return services;

        }
    }
}
