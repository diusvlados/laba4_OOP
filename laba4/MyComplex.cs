using System;

class MyComplex : IMyNumber<MyComplex>
{
    private double re;
    private double im;

    public MyComplex(double re, double im)
    {
        this.re = re;
        this.im = im;
    }

    public MyComplex(double re) : this(re, 0)
    {
    }

    public MyComplex Add(MyComplex b)
    {
        return new MyComplex(re + b.re, im + b.im);
    }

    public MyComplex Subtract(MyComplex b)
    {
        return new MyComplex(re - b.re, im - b.im);
    }

    public MyComplex Multiply(MyComplex b)
    {
        double real = re * b.re - im * b.im;
        double imag = re * b.im + im * b.re;

        return new MyComplex(real, imag);
    }

    public MyComplex Divide(MyComplex b)
    {
        double d = b.re * b.re + b.im * b.im;

        if (d == 0)
            throw new DivideByZeroException();

        double real = (re * b.re + im * b.im) / d;
        double imag = (im * b.re - re * b.im) / d;

        return new MyComplex(real, imag);
    }

    public override string ToString()
    {
        if (im < 0)
            return re + "-" + Math.Abs(im) + "i";
        else
            return re + "+" + im + "i";
    }
}