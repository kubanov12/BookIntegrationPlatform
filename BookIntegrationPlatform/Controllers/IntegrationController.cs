
using Microsoft.AspNetCore.Mvc;
using BookIntegrationPlatform.Services;
using BookIntegrationPlatform.DTOs;

namespace BookIntegrationPlatform.Controllers;

[ApiController]
[Route("api/[controller]")]
public class IntegrationController : ControllerBase
{
    private readonly BookIntegrationService _integrationService;

    public IntegrationController(
        BookIntegrationService integrationService)
    {
        _integrationService = integrationService;
    }

    // GET: api/Integration/preview/{isbn}
    [HttpGet("preview/{isbn}")]
    public async Task<IActionResult> GetPreview(string isbn)
    {
        if (string.IsNullOrWhiteSpace(isbn))
        {
            return BadRequest(new
            {
                message = "ISBN не может быть пустым."
            });
        }

        try
        {
            var book = await _integrationService
                .GetBookPreviewAsync(isbn.Trim());

            if (book == null)
            {
                return NotFound(new
                {
                    message = "Книга не найдена в Google Books."
                });
            }

            return Ok(book);
        }
        catch (HttpRequestException)
        {
            return StatusCode(503, new
            {
                message = "Google Books API временно недоступен."
            });
        }
        catch (TaskCanceledException)
        {
            return StatusCode(503, new
            {
                message = "Истекло время ожидания ответа Google Books."
            });
        }
    }

    // POST: api/Integration/catalogize
    [HttpPost("catalogize")]
    public async Task<IActionResult> Catalogize(
        [FromBody] CatalogingRequestDto request)
    {
        if (request == null ||
            string.IsNullOrWhiteSpace(request.ISBN))
        {
            return BadRequest(new
            {
                success = false,
                message = "Необходимо указать ISBN."
            });
        }

        string isbn = request.ISBN.Trim();

        try
        {
            // Сначала получаем информацию из Google Books
            var preview = await _integrationService
                .GetBookPreviewAsync(isbn);

            if (preview == null)
            {
                return NotFound(new
                {
                    success = false,
                    message = "Книга не найдена в Google Books."
                });
            }

            // Затем отправляем ISBN в собственный API
            var catalogResult = await _integrationService
                .CatalogizeBookAsync(isbn);

            int statusCode = catalogResult.StatusCode;

            var result = new IntegrationResultDto
            {
                Success = statusCode == 201,
                Message = statusCode == 201
                    ? "Книга успешно получена и каталогизирована."
                    : "Собственный API вернул ошибку.",
                Preview = preview,
                CatalogApiStatusCode = statusCode,
                CatalogResult = catalogResult.Response
            };

            return StatusCode(
                statusCode,
                result);
        }
        catch (HttpRequestException)
        {
            return StatusCode(503, new
            {
                success = false,
                message = "Не удалось подключиться к одному из API."
            });
        }
        catch (TaskCanceledException)
        {
            return StatusCode(503, new
            {
                success = false,
                message = "Истекло время ожидания ответа сервиса."
            });
        }
    }
    // GET: api/Integration/catalog
    [HttpGet("catalog")]
    public async Task<IActionResult> GetCatalog()
    {
        try
        {
            var result = await _integrationService.GetCatalogAsync();

            return StatusCode(
                result.StatusCode,
                result.Response
            );
        }
        catch (HttpRequestException)
        {
            return StatusCode(503, new
            {
                success = false,
                message = "Не удалось подключиться к BookCatalogAPI."
            });
        }
        catch (TaskCanceledException)
        {
            return StatusCode(503, new
            {
                success = false,
                message = "Истекло время ожидания BookCatalogAPI."
            });
        }
    }
}
