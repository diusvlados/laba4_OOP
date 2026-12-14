using System;
using System.Numerics;

class MyFrac : IMyNumber<MyFrac>, IComparable<MyFrac>
{
    private BigInteger nom;
    private BigInteger denom;

    public MyFrac(BigInteger nom, BigInteger denom)
    {
        if (denom == 0)
            throw new DivideByZeroException();

        BigInteger gcd = BigInteger.GreatestCommonDivisor(nom, denom);

        nom = nom / gcd;
        denom = denom / gcd;

        if (denom < 0)
        {
            nom = -nom;
            denom = -denom;
        }

        this.nom = nom;
        this.denom = denom;
    }

    public MyFrac(int nom, int denom)
        : this(new BigInteger(nom), new BigInteger(denom))
    {
    }

    public MyFrac(int nom) : this(nom, 1)
    {
    }

    public MyFrac Add(MyFrac b)
    {
        BigInteger n = nom * b.denom + b.nom * denom;
        BigInteger d = denom * b.denom;

        return new MyFrac(n, d);
    }

    public MyFrac Subtract(MyFrac b)//віднімання
    {
        BigInteger n = nom * b.denom - b.nom * denom;
        BigInteger d = denom * b.denom;

        return new MyFrac(n, d);
    }

    public MyFrac Multiply(MyFrac b)
    {
        return new MyFrac(nom * b.nom, denom * b.denom);
    }

    public MyFrac Divide(MyFrac b)
    {
        if (b.nom == 0)
            throw new DivideByZeroException();

        return new MyFrac(nom * b.denom, denom * b.nom);
    }

    public int CompareTo(MyFrac b)
    {
        BigInteger left = nom * b.denom;
        BigInteger right = b.nom * denom;

        return left.CompareTo(right);
    }

    public override string ToString()
    {
        return nom + "/" + denom;
    }
}