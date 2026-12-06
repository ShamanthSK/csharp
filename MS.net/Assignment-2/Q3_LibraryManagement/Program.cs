namespace Q3_LibraryManagement;

class Program
{
    static void Main(string[] args)
    {
        var book1 = new Book("978-0132350884", "Clean Code", "Robert C. Martin", 464);
        var refBook = new Book("978-0201633610", "Design Patterns", "Gamma et al.", 395, isReferenceOnly: true);
        var ebook = new EBook("978-1492051138", "C# in a Nutshell", "Joseph Albahari", 12.4);

        List<LibraryItem> catalog = new() { book1, refBook, ebook };

        Console.WriteLine("=== Library Catalog (Overriding & Abstract Methods) ===");
        foreach (LibraryItem item in catalog)
        {
            item.DisplayInfo();
            Console.WriteLine($"  Late fee for 4 days: {item.CalculateLateFee(4):C}");
        }

        Console.WriteLine("\n=== Method Hiding Demonstration ===");
        LibraryItem baseRef = book1;
        Console.Write("Base reference (LibraryItem): ");
        baseRef.ShowBorrowingRule();

        Console.Write("Derived reference (Book):     ");
        book1.ShowBorrowingRule();

        Console.Write("Derived reference (RefBook):  ");
        refBook.ShowBorrowingRule();

        Console.Write("Derived reference (EBook):    ");
        ebook.ShowBorrowingRule();
    }
}
