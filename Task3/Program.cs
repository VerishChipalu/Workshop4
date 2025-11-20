using System;

class Program
{
    static void Main(string[] args)
    {
        ParameterDemo pd = new ParameterDemo();

        int value = 5;
        pd.Increase(ref value);
        Console.WriteLine("Increased Value: " + value);

        pd.GetFullName(out string fullName);
        Console.WriteLine("Full Name: " + fullName);

        int result = pd.SumAll(5, 10, 15, 20);
        Console.WriteLine("Sum of Numbers: " + result);
    }
}