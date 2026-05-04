//main program
var account = new BankAccout();
account.Deposit(100);
Console.WriteLine($"Current balance: {account.Balance}");
//account.Balance=200; //compile error: cannot set private setter
class BankAccout
{
    private decimal balance;
    public decimal Balance
    {
        get => balance;
        private set=>balance=value;
    }
    public void Deposit(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Amount must be positive");
        Balance += amount;  
    }
}