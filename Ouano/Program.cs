using System;
class Program
{
    static void Main()
    {
        int num1 = 20;
        int num2 = 10;

        int sum = Add(num1, num2);
        int difference = Subtract(num1, num2);
        int product = Multiply(num1, num2);
        int quotient =Divide (num1, num2);

        Console.WriteLine("Sum: " + sum);
        Console.WriteLine("Difference: " + difference);
        Console.WriteLine("Product: " + product);
        Console.WriteLine("Quotient: " + quotient);
    }

    static int Add(int num1, int num2)
    {
        return num1 + num2;
    }

    static int Subtract(int num1, int num2)
    {
        return num1 - num2;
    }

    static int Multiply(int num1, int num2)
    {
        return num1 * num2;
    }

    static int Divide(int num1, int num2)
    {
        return num1 / num2;
    }
}