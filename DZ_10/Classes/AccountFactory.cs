using DZ_10.Interfaces;
using DZ_10.Model;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;


namespace DZ_10.Classes
{
    internal class AccountFactory
    {
        private Hashtable accounts = new Hashtable();

        private string Register(BankAccount account)
        {
            accounts.Add(account.AccountNumber, account);
            Console.WriteLine($"Фабрика: создан счет {account.AccountNumber}");
            return account.AccountNumber;
        }
        public string CreateAccount()
        {
            BankAccount account = new BankAccount();
            return Register(account);
        }
        public string CreateAccount(decimal initialBalance)
        {
            BankAccount account = new BankAccount(initialBalance);
            return Register(account);
        }
        public string CreateAccount(AccountType accType)
        {
            BankAccount account = new BankAccount(accType);
            return Register(account);
        }
        public string CreateAccount(decimal initialBalance, AccountType accType)
        {
            BankAccount account = new BankAccount(initialBalance, accType);
            return Register(account);
        }
        public IAccount GetAccount(string accountNumber)
        {
            return accounts[accountNumber] as BankAccount;
        }
        public void CloseAccount(string accountNumber)
        {
            if (accounts.Contains(accountNumber))
            {
                BankAccount account = accounts[accountNumber] as BankAccount;
                if (account != null)
                {
                    account.Dispose();
                }
                accounts.Remove(accountNumber);
                Console.WriteLine($"Счет {accountNumber} закрыт и удален из хранилища фабрики.");
            }
            else
            {
                Console.WriteLine($"Ошибка: счет {accountNumber} не найден.");
            }
        }
    }
}
