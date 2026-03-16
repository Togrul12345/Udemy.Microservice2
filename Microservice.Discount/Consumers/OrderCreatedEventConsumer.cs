using MassTransit;
using Microservice.Bus.Events;
using Microservice.Discount.Features.Discounts;
using Microservice.Discount.Repository;

namespace Microservice.Discount.Consumers
{
    public class OrderCreatedEventConsumer(IServiceProvider serviceProvider) : IConsumer<OrderCreatedEvent>
    {
        public async Task Consume(ConsumeContext<OrderCreatedEvent> context)
        {
            using var scope = serviceProvider.CreateScope();
            var appDbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var discount = new Microservice.Discount.Features.Discounts.Discount
            {
                Id = Guid.CreateVersion7(),
                UserId = context.Message.userId,
                Code = DiscountCodeGenerator.Generate(10),
                Created = DateTime.Now,
                Expired = DateTime.Now.AddMonths(1),
                Rate = 0.1f
            };
            appDbContext.Discounts.Add(discount);
            await appDbContext.SaveChangesAsync(context.CancellationToken);

        }
    }
}
