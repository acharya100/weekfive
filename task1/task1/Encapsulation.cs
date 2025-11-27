using System;

namespace Task1
{
    class BankAccount
    {
        private string accountNumber;
        private double balance;

        public string AccountNumber => accountNumber;

        public double Balance
        {
            get => balance;
            private set
            {
                if (value > 0)
                    balance = value;
                else
                    Console.WriteLine("Balance cannot be zero or negative!");
            }
        }

        public BankAccount(string accNumber, double initialBalance)
        {
            accountNumber = accNumber;
            Balance = initialBalance;
        }

        public void Deposit(double amount)
        {
            if (amount > 0)
            {
                balance += amount;
                Console.WriteLine($"Deposited: {amount}");
            }
            else
            {
                Console.WriteLine("Invalid deposit amount!");
            }
        }

        public void Withdraw(double amount)
        {
            if (amount > 0 && amount <= balance)
            {
                balance -= amount;
                Console.WriteLine($"Withdrawn: {amount}");
            }
            else
            {
                Console.WriteLine("Invalid withdraw amount!");
            }
        }
    }
}

