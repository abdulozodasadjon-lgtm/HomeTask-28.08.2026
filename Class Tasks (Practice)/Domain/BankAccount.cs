using System.Diagnostics;

namespace Domain;

public class BankAccount
{
    public int AccountNumber;
    decimal _balance;
    public string? Owner;
    public BankAccount(int accountnumber, decimal balance, string owner)
    {
        AccountNumber = accountnumber;
        _balance = balance;
        Owner = owner;
    }
    public void ToUp(decimal amount)
    {
        if(amount > 0)
        {
            _balance += amount;
            System.Console.WriteLine($"Sucesseful!");
        }
        else
        {
            System.Console.WriteLine($"Error!");
        }
    }
    public void Withdraw(decimal amount)
    {
        if(amount > 0 && _balance >= amount)
        {
            _balance -= amount;
            System.Console.WriteLine($"Sucesseful!");
        }
        else
        {
            System.Console.WriteLine($"Error!");
        }
    }
    public decimal PrintStatement()
    {
        return _balance;
    }
}
