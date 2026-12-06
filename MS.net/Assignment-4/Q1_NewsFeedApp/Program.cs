namespace Q1_NewsFeedApp;

public class NewsSubscriber
{
    public string Name { get; }

    public NewsSubscriber(string name)
    {
        Name = name;
    }

    public void OnArticleAdded(object sender, NewsArticleEventArgs e)
    {
        Console.WriteLine($"[Notification -> {Name}] NEW article added: {e.Article}");
    }

    public void OnArticleRemoved(object sender, NewsArticleEventArgs e)
    {
        Console.WriteLine($"[Notification -> {Name}] Article REMOVED: {e.Article}");
    }
}

class Program
{
    static void Main(string[] args)
    {
        var newsFeed = new NewsArticleCollection();
        var subscriber1 = new NewsSubscriber("Alice");
        var subscriber2 = new NewsSubscriber("Bob");

        // Subscribe to events
        newsFeed.ArticleAdded += subscriber1.OnArticleAdded;
        newsFeed.ArticleAdded += subscriber2.OnArticleAdded;
        newsFeed.ArticleRemoved += subscriber1.OnArticleRemoved;

        Console.WriteLine("=== Adding Articles ===");
        newsFeed.AddArticle(new NewsArticle(".NET 11 Released", "Technology", "Jane Doe"));
        newsFeed.AddArticle(new NewsArticle("Championship Finals Tonight", "Sports", "John Smith"));
        newsFeed.AddArticle(new NewsArticle("AI Advances in Healthcare", "Technology", "Priya Nair"));
        newsFeed.AddArticle(new NewsArticle("Global Markets Rally", "Finance", "Alex Chen"));

        Console.WriteLine("\n=== Filtering by Category: Technology ===");
        foreach (NewsArticle article in newsFeed.FilterByCategory("Technology"))
        {
            Console.WriteLine(article);
        }

        Console.WriteLine("\n=== Removing an Article ===");
        newsFeed.RemoveArticle("Championship Finals Tonight");

        Console.WriteLine("\n=== Remaining Articles (Custom Delegate Filter: All) ===");
        foreach (NewsArticle article in newsFeed.FilterArticles(_ => true))
        {
            Console.WriteLine(article);
        }
    }
}
