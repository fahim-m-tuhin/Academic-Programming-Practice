using System;

abstract class BankAccount
{
    public string AccountHolder { get; set; }
    public string AccountNumber { get; set; }
    public double Balance { get; set; }

    public BankAccount(string holder, string number, double balance)
    {
        AccountHolder = holder;
        AccountNumber = number;
        Balance = balance;
    }

    public void Deposit(double amount)
    {
        Balance += amount;
        Console.WriteLine($"{amount} deposited. New balance = {Balance}");
    }

    public abstract bool Withdraw(double amount);
    public abstract double InterestAmount();

    public void Show()
    {
        Console.WriteLine($"Holder: {AccountHolder}, Acc#: {AccountNumber}, Balance: {Balance}");
    }
}

class SavingsAccount : BankAccount
{
    public double InterestRate { get; set; }

    public SavingsAccount(string holder, string number, double balance, double rate)
        : base(holder, number, balance)
    {
        InterestRate = rate;
    }

    public override bool Withdraw(double amount)
    {
        if (Balance - amount >= 1000)
        {
            Balance -= amount;
            Console.WriteLine($"Withdrawn {amount}. New balance = {Balance}");
            return true;
        }
        Console.WriteLine("Withdrawal denied: Minimum balance rule!");
        return false;
    }

    public override double InterestAmount()
    {
        return (Balance * InterestRate) / 100;
    }
}

class CurrentAccount : BankAccount
{
    public CurrentAccount(string holder, string number, double balance)
        : base(holder, number, balance) { }

    public override bool Withdraw(double amount)
    {
        if (Balance >= amount)
        {
            Balance -= amount;
            Console.WriteLine($"Withdrawn {amount}. New balance = {Balance}");
            return true;
        }
        Console.WriteLine("Withdrawal denied: Insufficient funds!");
        return false;
    }

    public override double InterestAmount()
    {
        return 0;
    }
}

class FixedDepositAccount : BankAccount
{
    public double InterestRate { get; set; }
    public int Years { get; set; }

    public FixedDepositAccount(string holder, string number, double balance, double rate, int years)
        : base(holder, number, balance)
    {
        InterestRate = rate;
        Years = years;
    }

    public override bool Withdraw(double amount)
    {
        Console.WriteLine("Withdrawal not allowed before maturity!");
        return false;
    }

    public override double InterestAmount()
    {
        return (Balance * InterestRate * Years) / 100;
    }
}
