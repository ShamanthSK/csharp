namespace Q5_TypeConversions;

class Program
{
    static void Main(string[] args)
    {
        // 1. Implicit conversion (smaller to larger compatible type)
        int intVal = 42;
        double doubleFromInt = intVal;
        Console.WriteLine($"Implicit (int -> double): {intVal} -> {doubleFromInt}");

        // 2. Explicit conversion (casting)
        double pi = 3.14159;
        int truncatedPi = (int)pi;
        Console.WriteLine($"Explicit cast (double -> int): {pi} -> {truncatedPi}");

        // 3. Using Convert class
        string numText = "250";
        int convertedInt = Convert.ToInt32(numText);
        double convertedDouble = Convert.ToDouble("99.75");
        bool convertedBool = Convert.ToBoolean(1);
        Console.WriteLine($"Convert.ToInt32(\"250\"): {convertedInt}");
        Console.WriteLine($"Convert.ToDouble(\"99.75\"): {convertedDouble}");
        Console.WriteLine($"Convert.ToBoolean(1): {convertedBool}");

        // 4. Using Parse and TryParse
        decimal parsedDecimal = decimal.Parse("1234.56");
        bool isParsed = int.TryParse("789", out int tryParsedInt);
        Console.WriteLine($"decimal.Parse(\"1234.56\"): {parsedDecimal}");
        Console.WriteLine($"int.TryParse(\"789\"): success={isParsed}, value={tryParsedInt}");

        // 5. ToString() conversion
        int year = 2026;
        string yearStr = year.ToString();
        Console.WriteLine($"int.ToString(): \"{yearStr}\"");
    }
}
