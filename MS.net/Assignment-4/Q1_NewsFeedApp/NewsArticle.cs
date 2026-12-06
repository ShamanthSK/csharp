namespace Q1_NewsFeedApp;

public class NewsArticle
{
    public string Title { get; set; }
    public string Category { get; set; }
    public string Author { get; set; }
    public DateTime PublishedDate { get; set; }

    public NewsArticle(string title, string category, string author, DateTime? publishedDate = null)
    {
        Title = title;
        Category = category;
        Author = author;
        PublishedDate = publishedDate ?? DateTime.Now;
    }

    public override string ToString()
    {
        return $"[{Category}] \"{Title}\" by {Author} ({PublishedDate:yyyy-MM-dd})";
    }
}
