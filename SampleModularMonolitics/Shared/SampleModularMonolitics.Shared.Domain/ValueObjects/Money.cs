using SampleModularMonolitics.Shared.Domain.Exceptions;

namespace SampleModularMonolitics.Shared.Domain.ValueObjects
{

    /// <summary>
    /// مبلغ همراه با واحد پول. جمع و تفریق دو ارز متفاوت ممنوع است (خطا می‌دهد).
    /// هیچ گردکردنی خودکار انجام نمی‌شود؛ گرد کردن را صریحاً با Round انجام دهید.
    /// در دیتابیس به‌صورت decimal(19,4) نگاشت شود (در Infrastructure).
    /// </summary>
    public sealed class Money : BaseValueObject<Money>, IComparable<Money>
    {
        public decimal Amount { get; }

        public CurrencyCode Currency { get; }

        public Money(decimal amount, CurrencyCode currency)
        {
            if (currency.IsEmpty)
                throw new InvalidValueObjectStateException("ValidationErrorIsRequire", nameof(Currency));

            Amount = amount;
            Currency = currency;
        }

        public static Money Zero(CurrencyCode currency) => new(0m, currency);

        public static Money Rial(decimal amount) => new(amount, CurrencyCode.IRR);

        public bool IsZero => Amount == 0m;

        public bool IsNegative => Amount < 0m;

        public Money Add(Money other)
        {
            EnsureSameCurrency(other);
            return new Money(Amount + other.Amount, Currency);
        }

        public Money Subtract(Money other)
        {
            EnsureSameCurrency(other);
            return new Money(Amount - other.Amount, Currency);
        }

        public Money Negate() => new(-Amount, Currency);

        public Money Multiply(decimal factor) => new(Amount * factor, Currency);

        public Money Multiply(Percentage percentage) => new(percentage.Of(Amount), Currency);

        public Money Round(int decimals = 0, MidpointRounding mode = MidpointRounding.AwayFromZero) =>
            new(Math.Round(Amount, decimals, mode), Currency);

        public int CompareTo(Money? other)
        {
            if (other is null)
                return 1;

            EnsureSameCurrency(other);
            return Amount.CompareTo(other.Amount);
        }

        public static Money operator +(Money left, Money right)
        {
            ArgumentNullException.ThrowIfNull(left);
            return left.Add(right);
        }

        public static Money operator -(Money left, Money right)
        {
            ArgumentNullException.ThrowIfNull(left);
            return left.Subtract(right);
        }

        public static Money operator -(Money value)
        {
            ArgumentNullException.ThrowIfNull(value);
            return value.Negate();
        }

        public static Money operator *(Money left, decimal factor)
        {
            ArgumentNullException.ThrowIfNull(left);
            return left.Multiply(factor);
        }

        public static Money operator *(decimal factor, Money right)
        {
            ArgumentNullException.ThrowIfNull(right);
            return right.Multiply(factor);
        }

        private void EnsureSameCurrency(Money other)
        {
            ArgumentNullException.ThrowIfNull(other);

            if (Currency != other.Currency)
                throw new InvalidValueObjectStateException("ValidationErrorCurrencyMismatch", Currency.ToString(), other.Currency.ToString());
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Amount;
            yield return Currency;
        }

        public override string ToString() => $"{Amount} {Currency}";
    }
}
