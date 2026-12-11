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



            Console.WriteLine("\n--- Упражнение 12.2: рациональные числа ---");

            Rational r1 = new Rational(1, 2);
            Rational r2 = new Rational(2, 4); // сократится в 1/2

            Console.WriteLine($"r1 = {r1}, r2 = {r2}");
            Console.WriteLine($"r1 == r2: {r1 == r2}");          // True
            Console.WriteLine($"r1.Equals(r2): {r1.Equals(r2)}"); // True
            Console.WriteLine($"r1 > r2: {r1 > r2}");             // False

            Rational r3 = new Rational(3, 4);
            Console.WriteLine($"\n{r1} + {r3} = {r1 + r3}"); // 5/4
            Console.WriteLine($"{r1} - {r3} = {r1 - r3}");   // -1/4
            Console.WriteLine($"{r1} * {r3} = {r1 * r3}");   // 3/8
            Console.WriteLine($"{r1} / {r3} = {r1 / r3}");   // 2/3
            Console.WriteLine($"{r1} % {r3} = {r1 % r3}");   // остаток

            Console.WriteLine($"\n{r1}++ = {r1++}");         // было 1/2, вернуло 1/2
            Console.WriteLine($"теперь r1 = {r1}");          // стало 3/2
            Console.WriteLine($"--({r1}) = {--r1}");         // снова 1/2

            Console.WriteLine($"\nдробь -> float: {(float)r3}"); // 0.75
            Rational r4 = 5;                                      // int -> дробь
            Console.WriteLine($"int -> дробь: {r4}");             // 5/1
            int whole = (int)new Rational(7, 2);                  // дробь -> int
            Console.WriteLine($"дробь 7/2 -> int: {whole}");
        }
    }
}