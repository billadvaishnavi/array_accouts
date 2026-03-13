using System;
using System.Collections.Generic;
using System.Text;

namespace array_accouts
{
    internal class Account
    {
        public string accountNumber;
        public string name;
        public double balance;
        public string accountType;

        public Account(string name, double balance, string type)
        {
            Random r = new Random();
            accountNumber = "IDBI" + r.Next(10000, 99999);

            this.name = name;
            this.balance = balance;
            this.accountType = type;
        }

        public void Deposit(double amount)
        {
            balance += amount;
            Console.WriteLine("Amount Deposited");
        }

        public void Withdraw(double amount)
        {
            if (balance - amount >= 500)
            {
                balance -= amount;
                Console.WriteLine("Amount Withdrawn");
            }
            else
            {
                Console.WriteLine("Minimum balance 500 required");
            }
        }

        public void ViewBalance()
        {
            Console.WriteLine("Balance: " + balance);
        }
    }
}