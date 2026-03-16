using FluentValidation;

namespace Microservice.Payment.Features.Payment.Create
{
    public class CreatePaymentCommandValidator : AbstractValidator<CreatePaymentCommand>
    {
        public CreatePaymentCommandValidator()
        {
            RuleFor(x => x.amount).GreaterThan(0).WithMessage("Amount must be greater than 0");
            RuleFor(x => x.cardNumber).MaximumLength(16).WithMessage("Invalid card number");
            RuleFor(x => x.cardHolderName).NotEmpty().WithMessage("Card holder name cant be empty");
           
            RuleFor(x => x.cvv).Length(3).WithMessage("CVV must be 3 characters");
            RuleFor(x => x.orderCode).NotEmpty().WithMessage("Order code cant be empty");

        }
    }
}
