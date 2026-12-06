namespace Q3_LibraryManagement;

public class EBook : LibraryItem
{
    public double FileSizeMb { get; set; }

    public EBook(string isbn, string title, string author, double fileSizeMb)
        : base(isbn, title, author)
    {
        FileSizeMb = fileSizeMb;
    }

    public override decimal CalculateLateFee(int daysLate)
    {
        // E-books auto-expire, so no late fee
        return 0m;
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"  Format: E-Book ({FileSizeMb:F1} MB)");
    }

    public new void ShowBorrowingRule()
    {
        Console.WriteLine("E-Book Rule: Access automatically expires after 14 days.");
    }
}
