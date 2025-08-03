using ExchangeRateComparisonBR.Application.DTOs;
using FluentValidation;

namespace ExchangeRateComparisonBR.Api.Validations
{
    public class ExchangeRequestDtoValidator : AbstractValidator<ExchangeRequestDto>
    {
        public ExchangeRequestDtoValidator()
        {
            RuleFor(x => x.FromCurrency)
                .NotEmpty().WithMessage("FromCurrency is required.")
                .NotNull().WithMessage("FromCurrency cannot be null.")
                .Length(3).WithMessage("FromCurrency must be exactly 3 characters long.");

            RuleFor(x => x.ToCurrency)
                .NotEmpty().WithMessage("ToCurrency is required.")
                .NotNull().WithMessage("ToCurrency cannot be null.")
                .Length(3).WithMessage("ToCurrency must be exactly 3 characters long.");

            RuleFor(x => x.Amount)
                .GreaterThan(0).WithMessage("Amount must be greater than zero.")
                .NotNull().WithMessage("Amount cannot be null.")
                .Custom((amount, context) =>
                {
                    if (amount.ToString().Replace(".", "").Length > 18)
                    {
                        context.AddFailure("Amount must have a maximum of 18 digits in total.");
                    }
                });
        }
    }
}
