namespace Q2_HeightCategory;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Enter height in inches (press Enter for default 68): ");
        string? input = Console.ReadLine();
        double inches = string.IsNullOrWhiteSpace(input) ? 68.0 : double.Parse(input);

        double centimeters = inches * 2.54;
        string category;

        if (centimeters < 150)
        {
            category = "Dwarf / Short";
        }
        else if (centimeters < 165)
        {
            category = "Average Height";
        }
        else if (centimeters <= 195)
        {
            category = "Tall";
        }
        else
        {
            category = "Abnormal Height";
        }

        Console.WriteLine($"Height: {inches} inches = {centimeters:F2} cm");
        Console.WriteLine($"Category: {category}");
    }
}
