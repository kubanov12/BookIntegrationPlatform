using System.Text.Json;
using System.Net.Http.Json;
using BookIntegrationPlatform.Models;
using BookIntegrationPlatform.DTOs;
using Microsoft.Extensions.Configuration;

namespace BookIntegrationPlatform.Services;

public class BookIntegrationService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;

    public BookIntegrationService(
    IHttpClientFactory httpClientFactory,
    IConfiguration configuration)
    {
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
    }

    // Получение информации о книге через Google Books API
    public async Task<BookPreview?> GetBookPreviewAsync(string isbn)
    {
        var client = _httpClientFactory.CreateClient("GoogleBooks");

        string apiKey = _configuration[
            "ExternalServices:GoogleBooksApi:ApiKey"]
            ?? throw new InvalidOperationException(
                "Не задан ключ Google Books API.");

        string url =
            $"volumes?q=isbn:{Uri.EscapeDataString(isbn)}" +
            $"&key={Uri.EscapeDataString(apiKey)}";

        var response = await client.GetAsync(url);

        response.EnsureSuccessStatusCode();

        string json = await response.Content.ReadAsStringAsync();

        using var document = JsonDocument.Parse(json);

        var root = document.RootElement;

        if (!root.TryGetProperty("items", out var items) ||
            items.GetArrayLength() == 0)
        {
            return null;
        }

        var volumeInfo = items[0].GetProperty("volumeInfo");

        var book = new BookPreview
        {
            ISBN = isbn,
            Title = GetString(volumeInfo, "title"),
            Publisher = GetString(volumeInfo, "publisher"),
            PublishedDate = GetString(volumeInfo, "publishedDate"),
            Description = GetString(volumeInfo, "description")
        };

        if (volumeInfo.TryGetProperty("authors", out var authors))
        {
            foreach (var author in authors.EnumerateArray())
            {
                book.Authors.Add(author.GetString() ?? "");
            }
        }

        if (volumeInfo.TryGetProperty("imageLinks", out var images))
        {
            book.Thumbnail = GetString(images, "thumbnail");
        }

        return book;
    }

    // Передача ISBN в собственный BookCatalogAPI
    public async Task<(int StatusCode, string Response)> CatalogizeBookAsync(
        string isbn)
    {
        var client = _httpClientFactory.CreateClient("BookCatalog");

        var request = new
        {
            isbn = isbn
        };

        var response = await client.PostAsJsonAsync(
            "api/Books",
            request);

        string responseBody =
            await response.Content.ReadAsStringAsync();

        return ((int)response.StatusCode, responseBody);
    }

    // Безопасное получение строкового значения из JSON
    private static string GetString(
        JsonElement element,
        string propertyName)
    {
        if (element.TryGetProperty(propertyName, out var property) &&
            property.ValueKind == JsonValueKind.String)
        {
            return property.GetString() ?? "";
        }

        return "";
    }
    // Получение списка книг из собственного BookCatalogAPI
    public async Task<(int StatusCode, string Response)> GetCatalogAsync()
    {
        var client = _httpClientFactory.CreateClient("BookCatalog");

        var response = await client.GetAsync("api/Books");

        string responseBody =
            await response.Content.ReadAsStringAsync();

        return ((int)response.StatusCode, responseBody);
    }
}
