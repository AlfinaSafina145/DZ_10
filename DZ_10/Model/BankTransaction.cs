using System;
using System.Collections.Generic;
using System.Text;

namespace DZ_10.Model
{
    internal class BankTransaction
    {
        private readonly DateTime transactionDate;
        private readonly decimal amount;

        public BankTransaction(decimal amount)
        {
            this.transactionDate = DateTime.Now;
            this.amount = amount;
        }

        public DateTime TransactionDate
        {
            get { return transactionDate; }
        }

        public decimal Amount
        {
            get { return amount; }
        }

        public void PrintTransaction()
        {
            string operation;
            if (amount > 0)
            {
                operation = "Пополнение";
            }
            else
            {
                operation = "Снятие";
            }
            decimal absoluteAmount = Math.Abs(amount);
            Console.WriteLine($"[{transactionDate}] {operation} на сумму: {absoluteAmount} руб.");
        }
    }
}
