using System;

class BankAccount : IMyNumber<BankAccount>
{
    private decimal balance;

    public BankAccount(decimal balance)
    {
        this.balance = balance;
    }

    public BankAccount() : this(0)
    {
    }

    public BankAccount Add(BankAccount b)
    {
        return new BankAccount(balance + b.balance);
    }

    public BankAccount Subtract(BankAccount b)
    {
        if (b.balance > balance)
            throw new Exception("Недостатньо коштів!");

        return new BankAccount(balance - b.balance);
    }

    public BankAccount Multiply(BankAccount b)
    {
        return new BankAccount(balance * b.balance);
    }

    public BankAccount Divide(BankAccount b)
    {
        if (b.balance == 0)
            throw new DivideByZeroException();

        return new BankAccount(balance / b.balance);
    }

    public override string ToString()
    {
        return balance.ToString("F2") + " грн";
    }
}