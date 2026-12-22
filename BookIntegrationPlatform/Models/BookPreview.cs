
namespace BookIntegrationPlatform.Models;

public class BookPreview
{
    public string Title { get; set; } = string.Empty;

    public List<string> Authors { get; set; } = new();

    public string Publisher { get; set; } = string.Empty;

    public string PublishedDate { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string Thumbnail { get; set; } = string.Empty;

    public string ISBN { get; set; } = string.Empty;
}
