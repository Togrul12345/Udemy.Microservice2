using MassTransit;

namespace Microservice.Payment.Repositories
{
    public class Payment
    {
        public Payment(Guid userId, string orderCode, decimal amount)
        {
            CreatePayment(userId, orderCode, amount);

        }
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string OrderCode { get; set; }
        public DateTime Created { get; set; }
        public Status Status { get; set; }
        public decimal Amount { get; set; }
        public void SetStatus(Status status)
        {
            Status = status;
        }
        public void CreatePayment(Guid userId, string orderCode, decimal amount)
        {
            Id = Guid.CreateVersion7();
            UserId = userId;
            OrderCode = orderCode;
            Created = DateTime.UtcNow;
            Amount = amount;
            Status = Status.Pending;
        }
    }
    public enum Status
    {
        Success,
        Failed,
        Pending
    }
}
