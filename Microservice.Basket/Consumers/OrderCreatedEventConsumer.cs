using MassTransit;
using Microservice.Basket.Features.Basket;
using Microservice.Bus.Events;

namespace Microservice.Basket.Consumers
{
    public class OrderCreatedEventConsumer(IServiceProvider serviceProvider) : IConsumer<OrderCreatedEvent>
    {
        public async Task Consume(ConsumeContext<OrderCreatedEvent> context)
        {
            using var scope = serviceProvider.CreateScope();
            var basketService = scope.ServiceProvider.GetRequiredService<BasketService>();
           await basketService.RemoveBasketFromCacheAsync(context.Message.userId, context.CancellationToken);
        }
    }
}
