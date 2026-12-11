using System;
using System.Collections.Generic;
using System.Text;
using DZ_10.Model;

namespace DZ_10.Interfaces
{
    internal interface IAccount
    {
        string AccountNumber { get; }
        decimal Balance { get; }
        AccountType Type { get; }

        void Deposit(decimal amount);
        void Withdraw(decimal amount);
        void Transfer(IAccount targetAccount, decimal amount);
        void PrintInfo();
        void PrintHistory();
        void Dispose();
    }
}
