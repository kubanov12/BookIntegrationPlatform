
using BookIntegrationPlatform.Models;

namespace BookIntegrationPlatform.DTOs;

public class IntegrationResultDto
{
    public bool Success { get; set; }

    public string Message { get; set; } = string.Empty;

    public BookPreview? Preview { get; set; }

    public int? CatalogApiStatusCode { get; set; }

    public object? CatalogResult { get; set; }
}
