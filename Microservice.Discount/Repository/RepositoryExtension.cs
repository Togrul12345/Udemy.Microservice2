using Microservice.Discount.Options;
using Microservice.Discount.Repository;
using MongoDB.Driver;

namespace Microservice.Discount.Repository
{
    public static class RepositoryExtension
    {
        public static IServiceCollection ServiceExtension(this IServiceCollection services)
        {
            services.AddSingleton<IMongoClient, MongoClient>(a =>
            {
                var options = a.GetRequiredService<MongoOption>();
                return new MongoClient(options.Connectionstring);
            });
            services.AddScoped<AppDbContext>(a =>
            {
                var mongoClient = a.GetRequiredService<IMongoClient>();
                var options = a.GetRequiredService<MongoOption>();
                return AppDbContext.Create(mongoClient.GetDatabase(options.DatabaseName));
            });
            return services;
        }
    }
}
