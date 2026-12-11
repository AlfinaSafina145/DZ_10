using System;
using DZ_10.Classes;
using DZ_10.Interfaces;
using DZ_10.Model;

namespace DZ_10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            AccountFactory factory = new AccountFactory();

            string number1 = factory.CreateAccount(1000m, AccountType.Savings);
            string number2 = factory.CreateAccount(500m);

            IAccount acc1 = factory.GetAccount(number1);
            IAccount acc2 = factory.GetAccount(number2);

            acc1.PrintInfo();

            Console.WriteLine("\n--- Совершаем операции ---");
            acc1.Deposit(500m);
            acc1.Withdraw(200m);
            acc1.Transfer(acc2, 300m);

            acc1.PrintInfo();
            acc2.PrintInfo();

            acc1.PrintHistory();

            Console.WriteLine("\n--- Закрываем счет ---");
            factory.CloseAccount(number1);

            // Счета больше нет в фабрике — вернется null
            IAccount closed = factory.GetAccount(number1);
            if (closed == null)
            {
                Console.WriteLine("Счет закрыт, объекта больше нет в хранилище.");
            }
        }
    }
}