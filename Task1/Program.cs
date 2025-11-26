using System;

public class BankAccount
{
    private string accountNumber;
    private double balance;

   
    public string AccountNumber
    {
        get { return accountNumber; }
    }

  
    public double Balance
    {
        get { return balance; }
        private set
        {
            if (value > 0)
            {
                balance = value;
            }
            else
            {
                Console.WriteLine("Balance cannot be zero or negative!");
            }
        }
    }

 
    public BankAccount(string accNumber, double initialBalance)
    {
        accountNumber = accNumber;
        Balance = initialBalance;
    }

   
    public void Deposit(double amount)
    {
        if (amount > 0)
        {
            balance += amount;
            Console.WriteLine($"Deposited: {amount}");
        }
        else
        {
            Console.WriteLine("Deposit amount must be greater than zero!");
        }
    }

    public void Withdraw(double amount)
    {
        if (amount > 0 && amount <= balance)
        {
            balance -= amount;
            Console.WriteLine($"Withdrawn: {amount}");
        }
        else
        {
            Console.WriteLine("Invalid withdrawal amount!");
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        
        BankAccount myAcc = new BankAccount("ACC12345", 5000);

        Console.WriteLine("Account Number: " + myAcc.AccountNumber);
        Console.WriteLine("Initial Balance: " + myAcc.Balance);

        myAcc.Deposit(2000);
        myAcc.Withdraw(1500);

        Console.WriteLine("Remaining Balance: " + myAcc.Balance);
        Console.ReadLine();
    }
}
