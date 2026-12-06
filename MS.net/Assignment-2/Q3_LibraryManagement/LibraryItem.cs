namespace Q3_LibraryManagement;

public abstract class LibraryItem
{
    public string ISBN { get; set; }
    public string Title { get; set; }
    public string Author { get; set; }

    protected LibraryItem(string isbn, string title, string author)
    {
        ISBN = isbn;
        Title = title;
        Author = author;
    }

    // Abstract method
    public abstract decimal CalculateLateFee(int daysLate);

    // Virtual method
    public virtual void DisplayInfo()
    {
        Console.WriteLine($"ISBN: {ISBN} | Title: \"{Title}\" | Author: {Author}");
    }

    // Non-virtual method for method hiding demonstration
    public void ShowBorrowingRule()
    {
        Console.WriteLine("General Rule: Items can be borrowed for 14 days.");
    }
}
