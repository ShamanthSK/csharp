namespace Q3_LibraryManagement;

public partial class Book : LibraryItem
{
    public int PageCount { get; set; }
    public bool IsReferenceOnly { get; set; }

    public Book(string isbn, string title, string author, int pageCount, bool isReferenceOnly = false)
        : base(isbn, title, author)
    {
        PageCount = pageCount;
        IsReferenceOnly = isReferenceOnly;
    }
}
