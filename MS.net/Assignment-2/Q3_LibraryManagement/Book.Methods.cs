namespace Q3_LibraryManagement;

public partial class Book
{
    public override decimal CalculateLateFee(int daysLate)
    {
        if (daysLate <= 0) return 0m;
        return IsReferenceOnly ? daysLate * 5.00m : daysLate * 1.50m;
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"  Pages: {PageCount} | Reference Only: {IsReferenceOnly}");
    }

    // Method hiding with 'new'
    public new void ShowBorrowingRule()
    {
        Console.WriteLine(IsReferenceOnly
            ? "Book Rule: Reference books must be read inside the library."
            : "Book Rule: Regular books can be borrowed for 14 days with 1 renewal.");
    }
}
