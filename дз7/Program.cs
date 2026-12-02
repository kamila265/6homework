using System;

namespace Lab7_Ex2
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

        public BankAccount()
        {
            _accountNumber = GenerateAccountNumber();
            _balance = 0;
            _accountType = AccountType.Checking;
        }

        public BankAccount(decimal balance, AccountType accountType)
        {
            _accountNumber = GenerateAccountNumber();
            _balance = balance;
            _accountType = accountType;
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
            Console.WriteLine("Задача: Автогенерация уникального номера счета.");
            
            BankAccount acc1 = new BankAccount(500, AccountType.Savings);
            BankAccount acc2 = new BankAccount(1000, AccountType.Checking);
            acc1.PrintInfo();
            acc2.PrintInfo();
        }
    }
}