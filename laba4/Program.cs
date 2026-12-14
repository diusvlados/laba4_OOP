using System;
using System.Collections.Generic;

class Program
{
    static void testAPlusBSquare<T>(T a, T b) where T : IMyNumber<T>
    {
        Console.WriteLine("Тест (a+b)^2=a^2+2ab+b^2  a = " + a + ", b = " + b + " ===");

        T aPlusB = a.Add(b);

        Console.WriteLine("a = " + a);
        Console.WriteLine("b = " + b);
        Console.WriteLine("(a + b) = " + aPlusB);
        Console.WriteLine("(a+b)^2 = " + aPlusB.Multiply(aPlusB));
        Console.WriteLine(" = = = ");

        T curr = a.Multiply(a);

        Console.WriteLine("a^2 = " + curr);

        T wholeRightPart = curr;

        curr = a.Multiply(b);
        curr = curr.Add(curr);

        Console.WriteLine("2*a*b = " + curr);

        wholeRightPart = wholeRightPart.Add(curr);
        curr = b.Multiply(b);

        Console.WriteLine("b^2 = " + curr);

        wholeRightPart = wholeRightPart.Add(curr);

        Console.WriteLine("a^2+2ab+b^2 = " + wholeRightPart);
        Console.WriteLine("=== Finishing testing (a+b)^2=a^2+2ab+b^2 with a = " + a + ", b = " + b + " ===");
    }

    static void testSquaresDifference<T>(T a, T b) where T : IMyNumber<T>
    {
        Console.WriteLine("Перевірка різниці квадратів");

        Console.WriteLine("a = " + a);
        Console.WriteLine("b = " + b);

        T left = a.Subtract(b);

        T aSquare = a.Multiply(a);
        T bSquare = b.Multiply(b);

        T numerator = aSquare.Subtract(bSquare);
        T denominator = a.Add(b);

        T right = numerator.Divide(denominator);

        Console.WriteLine("a - b = " + left);
        Console.WriteLine("a^2 - b^2 = " + numerator);
        Console.WriteLine("a + b = " + denominator);
        Console.WriteLine("(a^2-b^2)/(a+b) = " + right);
    }

    static void testDivideByZero<T>(T a, T zero) where T : IMyNumber<T>
    {
        try
        {
            a.Divide(zero);
            Console.WriteLine("Error: division by zero allowed");
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("Division by zero is forbidden");
        }
    }

    static void Main(string[] args)
    {
        testAPlusBSquare(new MyFrac(1, 3), new MyFrac(1, 6));
        testAPlusBSquare(new MyComplex(1, 3), new MyComplex(1, 6));

        testSquaresDifference(new MyFrac(1, 3), new MyFrac(1, 6));
        testSquaresDifference(new MyComplex(1, 3), new MyComplex(1, 6));

        Console.WriteLine("Ділення на нуль");

        testDivideByZero(new MyFrac(1, 3), new MyFrac(0));
        testDivideByZero(new MyComplex(1, 3), new MyComplex(0));

        List<MyFrac> fractions = new List<MyFrac>()
        {
            new MyFrac(3, 4),
            new MyFrac(1, 2),
            new MyFrac(-1, 3),
            new MyFrac(1, 4),
            new MyFrac(5, 6)
        };

        fractions.Sort();

        Console.WriteLine("Впорядковані дроби");

        foreach (MyFrac f in fractions)
        {
            Console.WriteLine(f);
        }

        Console.ReadKey();
    }
}