using BookTracker.Models;
using Newtonsoft.Json;

namespace BookTracker.Services
{
    public class GoogleBooksService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<GoogleBooksService> _logger;

        public GoogleBooksService(
            HttpClient httpClient,
            IConfiguration configuration,
            ILogger<GoogleBooksService> logger)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<GoogleBooksResponse?> SearchBooksAsync(string query, int maxResults = 20, int startIndex = 0)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(query))
                {
                    _logger.LogWarning("Search query is empty");
                    return new GoogleBooksResponse();
                }

                var baseUrl = _configuration["GoogleBooks:BaseUrl"];
                var apiKey = _configuration["GoogleBooks:ApiKey"];

                if (string.IsNullOrEmpty(baseUrl))
                {
                    _logger.LogError("Google Books Base URL is not configured");
                    return null;
                }

                // API key yoksa da çalışabilir ama limitleri daha düşük olur
                var url = $"{baseUrl}?q={Uri.EscapeDataString(query)}&maxResults={maxResults}&startIndex={startIndex}";
                
                if (!string.IsNullOrEmpty(apiKey) && apiKey != "YOUR_GOOGLE_BOOKS_API_KEY")
                {
                    url += $"&key={apiKey}";
                }

                _logger.LogInformation($"Searching Google Books API with query: {query}");

                var response = await _httpClient.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    var jsonContent = await response.Content.ReadAsStringAsync();
                    var result = JsonConvert.DeserializeObject<GoogleBooksResponse>(jsonContent);
                    
                    _logger.LogInformation($"Google Books API returned {result?.TotalItems ?? 0} total items");
                    return result ?? new GoogleBooksResponse();
                }
                else
                {
                    _logger.LogError($"Google Books API returned error: {response.StatusCode} - {response.ReasonPhrase}");
                    return null;
                }
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Network error while calling Google Books API");
                return null;
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "Error deserializing Google Books API response");
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error while calling Google Books API");
                return null;
            }
        }

        public async Task<GoogleBookItem?> GetBookDetailsAsync(string googleBookId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(googleBookId))
                {
                    _logger.LogWarning("Google Book ID is empty");
                    return null;
                }

                var baseUrl = _configuration["GoogleBooks:BaseUrl"];
                var apiKey = _configuration["GoogleBooks:ApiKey"];

                if (string.IsNullOrEmpty(baseUrl))
                {
                    _logger.LogError("Google Books Base URL is not configured");
                    return null;
                }

                var url = $"{baseUrl}/{Uri.EscapeDataString(googleBookId)}";
                
                if (!string.IsNullOrEmpty(apiKey) && apiKey != "YOUR_GOOGLE_BOOKS_API_KEY")
                {
                    url += $"?key={apiKey}";
                }

                _logger.LogInformation($"Getting book details from Google Books API for ID: {googleBookId}");

                var response = await _httpClient.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    var jsonContent = await response.Content.ReadAsStringAsync();
                    var result = JsonConvert.DeserializeObject<GoogleBookItem>(jsonContent);
                    
                    _logger.LogInformation($"Successfully retrieved book details for ID: {googleBookId}");
                    return result;
                }
                else
                {
                    _logger.LogError($"Google Books API returned error for book ID {googleBookId}: {response.StatusCode} - {response.ReasonPhrase}");
                    return null;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error while getting book details for ID: {googleBookId}");
                return null;
            }
        }

        public Book ConvertToBook(GoogleBookItem googleBookItem)
        {
            var volumeInfo = googleBookItem.VolumeInfo;

            // ISBN bilgilerini çıkar
            var isbn10 = volumeInfo.IndustryIdentifiers
                ?.FirstOrDefault(id => id.Type == "ISBN_10")?.Identifier ?? string.Empty;
            var isbn13 = volumeInfo.IndustryIdentifiers
                ?.FirstOrDefault(id => id.Type == "ISBN_13")?.Identifier ?? string.Empty;

            // Yayın tarihini al (string olarak sakla)
            var publishedDate = volumeInfo.PublishedDate ?? string.Empty;

            // En iyi kalitedeki kapak resmini seç
            var thumbnailUrl = string.Empty;
            if (volumeInfo.ImageLinks != null)
            {
                thumbnailUrl = volumeInfo.ImageLinks.Large ??
                             volumeInfo.ImageLinks.Medium ??
                             volumeInfo.ImageLinks.Small ??
                             volumeInfo.ImageLinks.Thumbnail ??
                             volumeInfo.ImageLinks.SmallThumbnail ??
                             string.Empty;
            }

            return new Book
            {
                GoogleBooksId = googleBookItem.Id,
                Title = volumeInfo.Title ?? "Bilinmeyen Başlık",
                Authors = string.Join(", ", volumeInfo.Authors ?? new List<string>()),
                Description = volumeInfo.Description ?? string.Empty,
                ThumbnailUrl = thumbnailUrl,
                PublishedDate = publishedDate,
                PageCount = volumeInfo.PageCount > 0 ? volumeInfo.PageCount : null,
                Categories = string.Join(", ", volumeInfo.Categories ?? new List<string>()),
                Language = volumeInfo.Language ?? "tr",
                ISBN10 = isbn10,
                ISBN13 = isbn13,
                CreatedAt = DateTime.UtcNow
            };
        }
    }
}