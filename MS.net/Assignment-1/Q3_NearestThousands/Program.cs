namespace Q3_NearestThousands;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Enter an integer number (press Enter for default 4560): ");
        string? input = Console.ReadLine();
        int number = string.IsNullOrWhiteSpace(input) ? 4560 : int.Parse(input);

        int nearestThousand = (int)(Math.Round(number / 1000.0, MidpointRounding.AwayFromZero) * 1000);

        Console.WriteLine($"Input number: {number}");
        Console.WriteLine($"Nearest thousand: {nearestThousand}");
    }
}
