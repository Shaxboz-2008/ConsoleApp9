using System;


namespace ConsoleApp9
{
    enum Currency { RUB, USD, EUR }

    class Money
    {
        public decimal Amount { get; set; }
        public Currency Currency { get; set; }

        public Money(decimal amount, Currency currency)
        {
            Amount = amount;
            Currency = currency;
        }

        public Money ConvertTo(Currency target, decimal rate)
        {
            return new Money(Amount * rate, target);
        }
    }

    public class Wallet
    {
        private List<Money> list = new List<Money>();

        public void AddMoney(Money m) => list.Add(m);

        public decimal TotalInRub
        {
            get
            {
                decimal sum = 0;
                foreach (var m in list)
                {
                    if (m.Currency == Currency.RUB) sum += m.Amount;
                    if (m.Currency == Currency.USD) sum += m.Amount * 90;
                    if (m.Currency == Currency.EUR) sum += m.Amount * 100;
                }
                return sum;
            }
        }
    }

}
