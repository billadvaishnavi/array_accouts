using array_accouts;
using System;

namespace BankProgram
{
    class Program
    {
        static void Main(string[] args)
        {
            Account acc = null;
            int choice;

            do
            {
                Console.WriteLine("\n1. Create Account");
                Console.WriteLine("2. View Balance");
                Console.WriteLine("3. Deposit");
                Console.WriteLine("4. Withdraw");
                Console.WriteLine("5. Exit");
                Console.Write("Enter choice: ");
                choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        Console.Write("Enter Name: ");
                        string name = Console.ReadLine();

                        Console.Write("Enter Balance: ");
                        double bal = Convert.ToDouble(Console.ReadLine());

                        Console.Write("Enter Account Type: ");
                        string type = Console.ReadLine();

                        acc = new Account(name, bal, type);
                        Console.WriteLine("Account Created");
                        Console.WriteLine("Account Number: " + acc.accountNumber);
                        break;

                    case 2:
                        acc.ViewBalance();
                        break;

                    case 3:
                        Console.Write("Enter amount: ");
                        double dep = Convert.ToDouble(Console.ReadLine());
                        acc.Deposit(dep);
                        break;

                    case 4:
                        Console.Write("Enter amount: ");
                        double wd = Convert.ToDouble(Console.ReadLine());
                        acc.Withdraw(wd);
                        break;

                    case 5:
                        Console.WriteLine("Exit");
                        break;
                }

            } while (choice != 5);
        }
    }
}