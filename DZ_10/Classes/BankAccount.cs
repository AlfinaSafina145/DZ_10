using System;
using System.Collections.Generic;
using System.Text;
using DZ_10.Interfaces;
using DZ_10.Model;

namespace DZ_10.Classes
{
    internal class BankAccount : IAccount
    {
        private static int lastAccountNumber = 0;

        private static int GenerateAccountNumber()
        {
            lastAccountNumber++;
            return lastAccountNumber;
        }

        private string account_number;
        private decimal balance;
        private AccountType type;
        private Queue<BankTransaction> transactionHistory;

        internal BankAccount()
        {
            account_number = GenerateAccountNumber().ToString();
            transactionHistory = new Queue<BankTransaction>();
        }

        internal BankAccount(decimal initialBalance)
        {
            account_number = GenerateAccountNumber().ToString();
            transactionHistory = new Queue<BankTransaction>();
            Balance = initialBalance;
        }

        internal BankAccount(AccountType accType)
        {
            account_number = GenerateAccountNumber().ToString();
            transactionHistory = new Queue<BankTransaction>();
            Type = accType;
        }

        internal BankAccount(decimal initialBalance, AccountType accType)
        {
            account_number = GenerateAccountNumber().ToString();
            transactionHistory = new Queue<BankTransaction>();
            Balance = initialBalance;
            Type = accType;
        }

        public string AccountNumber
        {
            get { return account_number; }
        }

        public decimal Balance
        {
            get { return balance; }
            private set
            {
                if (value >= 0) balance = value;
                else Console.WriteLine("Ошибка: баланс не может быть отрицательным!");
            }
        }

        public AccountType Type
        {
            get { return type; }
            private set { type = value; }
        }

        public void Deposit(decimal amount)
        {
            if (amount > 0)
            {
                Balance += amount;
                transactionHistory.Enqueue(new BankTransaction(amount));
                Console.WriteLine($"Счет {AccountNumber} пополнен на {amount} руб.");
            }
            else
            {
                Console.WriteLine("Ошибка: сумма пополнения должна быть больше нуля.");
            }
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Ошибка: сумма снятия должна быть больше нуля.");
            }
            else if (amount > Balance)
            {
                Console.WriteLine("Ошибка: недостаточно средств на счете.");
            }
            else
            {
                Balance -= amount;
                transactionHistory.Enqueue(new BankTransaction(-amount));
                Console.WriteLine($"Со счета {AccountNumber} успешно снято {amount} руб.");
            }
        }

        public void Transfer(IAccount targetAccount, decimal amount)
        {
            Console.WriteLine($"\n--- Попытка перевода {amount} руб. со счета {this.AccountNumber} на счет {targetAccount.AccountNumber} ---");

            if (amount <= 0)
            {
                Console.WriteLine("Ошибка: сумма перевода должна быть больше нуля.");
                return;
            }

            if (amount > Balance)
            {
                Console.WriteLine("Ошибка: недостаточно средств для перевода.");
                return;
            }

            this.Withdraw(amount);
            targetAccount.Deposit(amount);

            Console.WriteLine($"Перевод {amount} руб. выполнен успешно.");
        }

        public void PrintInfo()
        {
            Console.WriteLine($"[Счет {AccountNumber}] Баланс: {Balance} руб. | Тип: {Type}");
        }

        public void PrintHistory()
        {
            Console.WriteLine($"\n--- История транзакций по счету {AccountNumber} ---");
            if (transactionHistory.Count == 0)
            {
                Console.WriteLine("История пуста.");
            }
            foreach (var trans in transactionHistory)
            {
                trans.PrintTransaction();
            }
        }

        public void Dispose()
        {
            GC.SuppressFinalize(this);

            string fileName = $"history_{account_number}.txt";

            List<string> lines = new List<string>();
            lines.Add($"История операций по счету: {account_number}");

            foreach (var trans in transactionHistory)
            {
                string operation;
                if (trans.Amount > 0)
                {
                    operation = "Пополнение";
                }
                else
                {
                    operation = "Снятие";
                }
                lines.Add($"{trans.TransactionDate} | {operation} | {Math.Abs(trans.Amount)} руб.");
            }
            File.WriteAllLines(fileName, lines);
            Console.WriteLine($"\n[Dispose] История по счету {account_number} сохранена в файл {fileName}");
        }

        //  Упражнение 12.1
        public static bool operator ==(BankAccount left, BankAccount right)
        {
            if (ReferenceEquals(left, right)) return true;
            if (left is null || right is null) return false;
            return left.AccountNumber == right.AccountNumber;
        }

        public static bool operator !=(BankAccount left, BankAccount right)
        {
            return !(left == right);
        }

        public override bool Equals(object obj)
        {
            if (obj is BankAccount other)
                return this == other;
            return false;
        }

        public override int GetHashCode()
        {
            return AccountNumber.GetHashCode();
        }

        public override string ToString()
        {
            return $"[Счет {AccountNumber}] Баланс: {Balance} руб. | Тип: {Type}";
        }



    }
}
