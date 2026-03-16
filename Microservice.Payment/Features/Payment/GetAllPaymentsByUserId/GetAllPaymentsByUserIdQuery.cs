using MediatR;
using Microservice.Shared;

namespace Microservice.Payment.Features.Payment.GetAllPaymentsByUserId
{
    public record GetAllPaymentsByUserIdQuery:IService<List<GetAllPaymentsByUserIdResponse>>;

}
