using System;
using DZ_10.Classes;
using DZ_10.Interfaces;
using DZ_10.Model;

namespace DZ_10
{
    internal class Program
    {
        static int CompareByTitle(Book a, Book b)
        {
            return string.Compare(a.Title, b.Title);
        }

        static int CompareByAuthor(Book a, Book b)
        {
            return string.Compare(a.Author, b.Author);
        }

        static int CompareByPublisher(Book a, Book b)
        {
            return string.Compare(a.Publisher, b.Publisher);
        }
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

            Console.WriteLine("\n Домашнее задание 12.1: комплексные числа");

            Complex c1 = new Complex(3, 4);
            Complex c2 = new Complex(1, -2);
            Complex c3 = new Complex(3, 4);

            Console.WriteLine($"c1 = {c1}");
            Console.WriteLine($"c2 = {c2}");
            Console.WriteLine($"c1 + c2 = {c1 + c2}");            // 4 + 2i
            Console.WriteLine($"c1 - c2 = {c1 - c2}");            // 2 + 6i
            Console.WriteLine($"c1 * c2 = {c1 * c2}");            // 11 - 2i
            Console.WriteLine($"c1 == c3: {c1 == c3}");           // True
            Console.WriteLine($"c1 == c2: {c1 == c2}");           // False
            Console.WriteLine($"c1.Equals(c3): {c1.Equals(c3)}"); // True


            Console.WriteLine("\n--- Домашнее задание 12.2: делегаты и сортировка книг ---");

            BookContainer container = new BookContainer(5);
            container.Add(new Book("Война и мир", "Толстой", "Просвещение"));
            container.Add(new Book("Преступление и наказание", "Достоевский", "АСТ"));
            container.Add(new Book("Мастер и Маргарита", "Булгаков", "Эксмо"));
            container.Add(new Book("Евгений Онегин", "Пушкин", "Наука"));

            container.Print("Исходный порядок");

            BookComparison byTitle = new BookComparison(CompareByTitle);
            BookComparison byAuthor = new BookComparison(CompareByAuthor);
            BookComparison byPublisher = new BookComparison(CompareByPublisher);

            container.Sort(byTitle);
            container.Print("Сортировка по названию");

            container.Sort(byAuthor);
            container.Print("Сортировка по автору");

            container.Sort(byPublisher);
            container.Print("Сортировка по издательству");

        }
    }
}