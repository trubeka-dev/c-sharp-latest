using System;
namespace aasd
{
    class Program
    {
        static void Main(string[] args)
        {
            BankAccount mine = new BankAccount() { Owner = "Vanya"};
            mine.Deposit(250);
            Console.WriteLine(mine.Owner + " " + mine.Status + " " + mine.Balance);
        }
        public class BankAccount
        {
            private string _owner = string.Empty;
            public string Owner
            { get => _owner;
                init
                {
                    if (value == null || value == string.Empty)
                    {
                        throw new ArgumentException("Owner value cant be null or empty");
                    }
                    _owner = value;
                }
            }
            private decimal _balance;
            public decimal Balance
            {
                get => _balance;
                private set
                {
                    if (value < 0)
                    {
                        throw new ArgumentException("value of balance cant be < 0");
                    }
                    _balance = value;
                }
            }
            public string Status => (Balance > 0) ? "Active" : "Empty";
            
            public decimal Deposit(decimal amount)
            {
                if (amount > 0)
                {
                    return Balance += amount;
                }
                else throw new ArgumentException("Cannot deposit <= 0");
            }
        }
    }
}