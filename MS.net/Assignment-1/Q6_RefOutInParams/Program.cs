namespace Q6_RefOutInParams;

class Program
{
    static void Increment(ref int number)
    {
        number += 1;
    }

    static void Calculate(int a, int b, out int sum, out int difference)
    {
        sum = a + b;
        difference = a - b;
    }

    static void Display(in int number)
    {
        // 'in' makes 'number' read-only inside this method
        Console.WriteLine($"Display (in): {number}");
    }

    static int CalculateTotal(params int[] numbers)
    {
        int total = 0;
        foreach (int n in numbers)
        {
            total += n;
        }
        return total;
    }

    static void Main(string[] args)
    {
        // ref demonstration
        int value = 10;
        Console.WriteLine($"Before Increment: {value}");
        Increment(ref value);
        Console.WriteLine($"After Increment (ref): {value}");

        // out demonstration
        Calculate(25, 10, out int sum, out int difference);
        Console.WriteLine($"Calculate(25, 10) -> Sum: {sum}, Difference: {difference}");

        // in demonstration
        int readOnlyVal = 99;
        Display(in readOnlyVal);

        // params demonstration
        int total1 = CalculateTotal(1, 2, 3);
        int total2 = CalculateTotal(10, 20, 30, 40, 50);
        Console.WriteLine($"CalculateTotal(1, 2, 3): {total1}");
        Console.WriteLine($"CalculateTotal(10, 20, 30, 40, 50): {total2}");
    }
}
