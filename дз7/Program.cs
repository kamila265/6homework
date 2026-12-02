using System;

namespace Lab7_Ex3
{
    public enum AccountType { Savings, Checking, Deposit }

    public class BankAccount
    {
        private static long _lastAccountNumber = 1000000000;
        private string _accountNumber;
        private decimal _balance;
        private AccountType _accountType;

        private static string GenerateAccountNumber()
        {
            _lastAccountNumber++;
            return _lastAccountNumber.ToString();
        }

        public BankAccount(decimal balance, AccountType accountType)
        {
            _accountNumber = GenerateAccountNumber();
            _balance = balance;
            _accountType = accountType;
        }

        public void Deposit(decimal amount)
        {
            if (amount <= 0) return;
            _balance += amount;
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= 0) return;
            if (_balance >= amount) _balance -= amount;
        }

        public void PrintInfo()
        {
            Console.WriteLine($"Счет: {_accountNumber}, Баланс: {_balance}, Тип: {_accountType}");
        }
    }

    class Program
    {
        static void Main()
        {
            Console.WriteLine("Задача: Добавить методы снятия и пополнения с проверкой баланса.");
            
            BankAccount account = new BankAccount(1000, AccountType.Savings);
            account.Deposit(500);
            account.Withdraw(2000);
            account.Withdraw(1200);
            account.PrintInfo();
        }
    }
}