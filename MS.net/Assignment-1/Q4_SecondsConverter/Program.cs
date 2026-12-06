namespace Q4_SecondsConverter;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Enter total seconds (press Enter for default 35000000): ");
        string? input = Console.ReadLine();
        long totalSeconds = string.IsNullOrWhiteSpace(input) ? 35000000L : long.Parse(input);

        const long SecondsPerMinute = 60;
        const long SecondsPerHour = 60 * SecondsPerMinute;
        const long SecondsPerDay = 24 * SecondsPerHour;
        const long SecondsPerYear = 365 * SecondsPerDay;

        long years = totalSeconds / SecondsPerYear;
        long remaining = totalSeconds % SecondsPerYear;

        long days = remaining / SecondsPerDay;
        remaining %= SecondsPerDay;

        long hours = remaining / SecondsPerHour;
        remaining %= SecondsPerHour;

        long minutes = remaining / SecondsPerMinute;
        long seconds = remaining % SecondsPerMinute;

        Console.WriteLine($"Total Seconds: {totalSeconds}");
        Console.WriteLine($"{years} Years, {days} Days, {hours} Hours, {minutes} Minutes, {seconds} Seconds");
    }
}
