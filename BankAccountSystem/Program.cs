using System.Security.Principal;
using System;
using System.Collections.Generic;

class BankAccount
{
    public string AccountNumber { get; set; }
    public string OwnerName { get; set; }
    public decimal Balance { get; protected set; }
    
    public BankAccount(string accountNumber,string ownerName,decimal balance) {
        AccountNumber = accountNumber;
        OwnerName = ownerName;
        Balance = balance;
    }
    public void Deposit(decimal amount)
    {
        if (amount > 0)
        {
            Balance += amount;
        }
    }
    public void Withdraw(decimal amount)
    {
        if (amount <= Balance)
        {
            Balance -= amount;
        }
        else
        {
            Console.WriteLine("Invalid process.");
        }
    }
    public virtual void PrintStatement()
    {
        Console.WriteLine($"Account Number: {AccountNumber}");
        Console.WriteLine($"Owner Name: {OwnerName}");
        Console.WriteLine($"Balance: {Balance:C}");
    }

}

class SavingsAccount : BankAccount
{
    public SavingsAccount(string accountNumber, string ownerName, decimal balance, decimal interestRate)
        : base(accountNumber, ownerName, balance)
    {
        InterestRate = interestRate;
    }
    public decimal InterestRate { get; set; }
    public void ApplyInterest()
    {
        Balance += Balance * InterestRate;
    }
}

class Bank
{
    public List<BankAccount> Accounts { get; set; } = new List<BankAccount>();
    public BankAccount FindAccount( string accountNumber)
    {
        return Accounts.Find(account => account.AccountNumber == accountNumber);
    }
    public void Transfer(BankAccount fromAccount, BankAccount toAccount,decimal amount)
    {
        if (fromAccount == null || toAccount == null)
        {
            Console.WriteLine("Invalid account.");
            return;
        }

        if (amount <= 0)
        {
            Console.WriteLine("Invalid amount.");
            return;
        }

        if (amount > fromAccount.Balance)
        {
            Console.WriteLine("Insufficient funds in account.");
            return;
        }

        fromAccount.Withdraw(amount);
        toAccount.Deposit(amount);

    }
    public void PrintAllAccounts()
    {
        foreach (var account in Accounts)
        {
            account.PrintStatement();
        }
    }
}
class MyApp
{
    static void Main()
    {
        Bank bank = new Bank();

        // Create accounts
        BankAccount acc1 = new BankAccount("55621", "Ali", 2000);
        BankAccount acc2 = new BankAccount("55244", "Ahmad", 1500);
        SavingsAccount sav1 = new SavingsAccount("20556", "Hasan", 3000, 0.05m);

        // Add accounts to bank
        bank.Accounts.Add(acc1);
        bank.Accounts.Add(acc2);
        bank.Accounts.Add(sav1);

        Console.WriteLine("BEFORE OPERATIONS");
        bank.PrintAllAccounts();

        // Perform operations
        acc1.Deposit(500);
        acc2.Withdraw(300);
        bank.Transfer(acc1, acc2, 200);
        sav1.ApplyInterest();

        Console.WriteLine("\n AFTER OPERATIONS");
        bank.PrintAllAccounts();

        
    }
}