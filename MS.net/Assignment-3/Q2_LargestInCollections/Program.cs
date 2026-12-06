namespace Q2_LargestInCollections;

class Program
{
    /// <summary>
    /// Finds the largest number in each collection respectively.
    /// </summary>
    static List<int> FindLargestNumbers(IEnumerable<IEnumerable<int>> collections)
    {
        var largestNumbers = new List<int>();

        foreach (IEnumerable<int> collection in collections)
        {
            List<int> items = collection.ToList();
            if (items.Count == 0)
            {
                throw new ArgumentException("Each collection must contain at least one element.");
            }

            int max = items[0];
            foreach (int num in items)
            {
                if (num > max)
                {
                    max = num;
                }
            }
            largestNumbers.Add(max);
        }

        return largestNumbers;
    }

    static void Main(string[] args)
    {
        var groupOfCollections = new List<List<int>>
        {
            new() { 12, 45, 7, 89, 23 },
            new() { -10, -3, -25, -1 },
            new() { 100, 250, 175, 420, 310 },
            new() { 5, 18, 9 }
        };

        List<int> results = FindLargestNumbers(groupOfCollections);

        for (int i = 0; i < groupOfCollections.Count; i++)
        {
            Console.WriteLine($"Collection {i + 1}: [{string.Join(", ", groupOfCollections[i])}] -> Largest: {results[i]}");
        }
    }
}
