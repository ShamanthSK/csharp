namespace Q1_NewsFeedApp;

// Custom delegate for filtering articles
public delegate bool ArticleFilterDelegate(NewsArticle article);

// EventArgs carrying the article involved in add/remove events
public class NewsArticleEventArgs : EventArgs
{
    public NewsArticle Article { get; }

    public NewsArticleEventArgs(NewsArticle article)
    {
        Article = article;
    }
}

// Custom delegate for collection change notifications
public delegate void NewsArticleChangedHandler(object sender, NewsArticleEventArgs e);

public class NewsArticleCollection
{
    private readonly List<NewsArticle> _articles = new();

    public event NewsArticleChangedHandler? ArticleAdded;
    public event NewsArticleChangedHandler? ArticleRemoved;

    public void AddArticle(NewsArticle article)
    {
        _articles.Add(article);
        OnArticleAdded(article);
    }

    public bool RemoveArticle(string title)
    {
        NewsArticle? found = _articles.FirstOrDefault(a =>
            a.Title.Equals(title, StringComparison.OrdinalIgnoreCase));

        if (found is null)
        {
            return false;
        }

        _articles.Remove(found);
        OnArticleRemoved(found);
        return true;
    }

    public List<NewsArticle> FilterByCategory(string category)
    {
        return FilterArticles(article =>
            article.Category.Equals(category, StringComparison.OrdinalIgnoreCase));
    }

    public List<NewsArticle> FilterArticles(ArticleFilterDelegate filter)
    {
        var results = new List<NewsArticle>();
        foreach (NewsArticle article in _articles)
        {
            if (filter(article))
            {
                results.Add(article);
            }
        }
        return results;
    }

    protected virtual void OnArticleAdded(NewsArticle article)
    {
        ArticleAdded?.Invoke(this, new NewsArticleEventArgs(article));
    }

    protected virtual void OnArticleRemoved(NewsArticle article)
    {
        ArticleRemoved?.Invoke(this, new NewsArticleEventArgs(article));
    }
}
