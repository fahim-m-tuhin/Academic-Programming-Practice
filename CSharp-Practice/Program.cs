using System;
class Program
{
    static void Main()
    {
        BankAccount acc1 = new SavingsAccount("Puspita", "S123", 5000, 5);
        BankAccount acc2 = new CurrentAccount("Rahim", "C456", 3000);
        BankAccount acc3 = new FixedDepositAccount("Karim", "F789", 1000, 10, 5);
        List<BankAccount> accounts = new List<BankAccount> { acc1, acc2, acc3 };
        foreach (var acc in accounts)
        {
            acc.Show();
            acc.Deposit(1000);
            acc.Withdraw(2000);
            Console.WriteLine("Interest: " + acc.InterestAmount());
            Console.WriteLine();
        }
    }
}
