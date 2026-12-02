using System;

namespace Lab7_Ex1
{
    public enum AccountType { Savings, Checking, Deposit }

    public class BankAccount
    {
        private string _accountNumber;
        private decimal _balance;
        private AccountType _accountType;

        public BankAccount()
        {
            _accountNumber = "Неизвестен";
            _balance = 0;
            _accountType = AccountType.Checking;
        }

        public BankAccount(string accountNumber, decimal balance, AccountType accountType)
        {
            _accountNumber = accountNumber;
            _balance = balance;
            _accountType = accountType;
        }

        public void SetAccountNumber(string accountNumber) => _accountNumber = accountNumber;
        public void SetBalance(decimal balance) => _balance = balance;
        public void SetAccountType(AccountType accountType) => _accountType = accountType;

        public string GetAccountNumber() => _accountNumber;
        public decimal GetBalance() => _balance;
        public AccountType GetAccountType() => _accountType;

        public void PrintInfo()
        {
            Console.WriteLine($"Счет: {_accountNumber}, Баланс: {_balance}, Тип: {_accountType}");
        }
    }

    class Program
    {
        static void Main()
        {
            Console.WriteLine("Задача: Создать класс счета с закрытыми полями и методами доступа.");
            
            BankAccount account = new BankAccount();
            account.SetAccountNumber("123456");
            account.SetBalance(1000);
            account.SetAccountType(AccountType.Savings);
            account.PrintInfo();
        }
    }
}