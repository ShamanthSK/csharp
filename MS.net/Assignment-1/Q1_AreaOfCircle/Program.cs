namespace Q1_AreaOfCircle;

class Program
{
    static void Main(string[] args)
    {
        double radius = 3.14;
        double area = Math.PI * radius * radius;

        Console.WriteLine($"Radius: {radius}");
        Console.WriteLine($"Area of Circle: {area:F4}");
    }
}
