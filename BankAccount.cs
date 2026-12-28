 public class BankAccount
{
    private decimal _balance;

    public  string AccountHolder;


    public BankAccount(string AccountHolderName , decimal initialbalance)
    {
        AccountHolder = AccountHolderName;
        if(initialbalance < 0)
        {
            throw new ArgumentException("Invalid initialbalance");
        }
        _balance = initialbalance;
    }
    public void getBalance()
    {
        Console.WriteLine($"Balance: {_balance}");
    }
    
    public void Deposit(decimal Amount)
    {
        _balance += Amount;
    }

    public void Withdraw(decimal Amount)
    {
        if(Amount > _balance)
        {
            throw new ArgumentException("Insufficent Amount");
        }

        _balance -= Amount;
    }


}