using Ardalis.Result;
using CDM.Web.Client.Services.DTOs;
using Microsoft.AspNetCore.Components;
using System.Net.Http.Json;

namespace CDM.Web.Client.Services;

public interface IApiClientService
{
    Task<PagedResult<List<AuthorityDto>>?> GetAuthoritiesAsync(GetAuthoritiesRequest request);
    Task<PagedResult<List<AuthorityDto>>?> GetAuthoritiesAsync(int page = 1, int pageSize = 10, string? searchText = null);
    Task<PagedResult<List<CouncilorDto>>?> GetCouncilorsAsync(GetCouncilorsRequest request);
    Task<PagedResult<List<CouncilorDto>>?> GetCouncilorsAsync(int page = 1, int pageSize = 10, string? searchText = null);

    Task<PagedResult<List<PublicDocumentDto>>?> GetRegulationsAsync(GetDocumentsRequest request);
    Task<PagedResult<List<PublicDocumentDto>>?> GetRegulationsAsync(int page = 1, int pageSize = 10, string? searchText = null);
    Task<PagedResult<List<PublicDocumentDto>>?> GetResolutionsAsync(GetDocumentsRequest request);
    Task<PagedResult<List<PublicDocumentDto>>?> GetResolutionsAsync(int page = 1, int pageSize = 10, string? searchText = null);
    Task<PagedResult<List<PublicDocumentDto>>?> GetDocumentsAsync(GetDocumentsRequest request);
    Task<PagedResult<List<PublicDocumentDto>>?> GetDocumentsAsync(int page = 1, int pageSize = 10, string? searchText = null);

    Task<Stream?> DownloadDocumentAsync(Guid documentId);
    Task<string?> GetDocumentDownloadUrl(Guid documentId);
    Task<string?> GetDocumentViewUrl(Guid documentId);

    Task<Result<Guid>?> CreateContactMessageAsync(CreateContactMessageRequest request);
}

public class ApiClientService : IApiClientService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<NewsService> _logger;
    private readonly string _apiBaseUrl;
    private readonly NavigationManager _navigationManager;
 
    public ApiClientService(
      HttpClient httpClient,
      ILogger<NewsService> logger,
      IConfiguration configuration,
      NavigationManager navigationManager)
    {
        _httpClient = httpClient;
        _logger = logger;
        _navigationManager = navigationManager;
        _apiBaseUrl = configuration["ApiSettings:BaseUrl"] ?? string.Empty;

        // Si no está configurado, usar la base del HttpClient
        if (string.IsNullOrEmpty(_apiBaseUrl) && _httpClient.BaseAddress != null)
        {
            _apiBaseUrl = _httpClient.BaseAddress.ToString();
        }
    }
    public async Task<PagedResult<List<AuthorityDto>>?> GetAuthoritiesAsync(int page = 1, int pageSize = 10, string? searchText = null)
    {
        var request = new GetAuthoritiesRequest
        {
            Page = page,
            PageSize = pageSize,
            SearchText = searchText,
        };

        return await GetAuthoritiesAsync(request);
    }

    public async Task<PagedResult<List<AuthorityDto>>?> GetAuthoritiesAsync(GetAuthoritiesRequest request)
    {
        try
        {
            var queryString = ToQueryString(request);
            var response = await _httpClient.GetAsync($"/api/members/authorities{queryString}");

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<PagedResult<List<AuthorityDto>>>();
            }

            _logger.LogWarning("Error fetching news: {StatusCode}", response.StatusCode);
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching news");
            return null;
        }
    }
    private static string ToQueryString(GetAuthoritiesRequest request)
    {
        var queryParams = new List<string>();

        if (request.Page != 1) queryParams.Add($"page={request.Page}");
        if (request.PageSize != 10) queryParams.Add($"pageSize={request.PageSize}");
        if (!string.IsNullOrEmpty(request.SearchText)) queryParams.Add($"searchText={Uri.EscapeDataString(request.SearchText)}");

        return queryParams.Any() ? $"?{string.Join("&", queryParams)}" : "";
    }

    private static string ToQueryString(GetCouncilorsRequest request)
    {
        var queryParams = new List<string>();

        if (request.Page != 1) queryParams.Add($"page={request.Page}");
        if (request.PageSize != 10) queryParams.Add($"pageSize={request.PageSize}");
        if (!string.IsNullOrEmpty(request.SearchText)) queryParams.Add($"searchText={Uri.EscapeDataString(request.SearchText)}");

        return queryParams.Any() ? $"?{string.Join("&", queryParams)}" : "";
    }

    public async Task<PagedResult<List<CouncilorDto>>?> GetCouncilorsAsync(GetCouncilorsRequest request)
    {

        try
        {
            var queryString = ToQueryString(request);
            var response = await _httpClient.GetAsync($"/api/members/councilors{queryString}");

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<PagedResult<List<CouncilorDto>>>();
            }

            _logger.LogWarning("Error fetching news: {StatusCode}", response.StatusCode);
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching news");
            return null;
        }
    }

    public async Task<PagedResult<List<CouncilorDto>>?> GetCouncilorsAsync(int page = 1, int pageSize = 10, string? searchText = null)
    {
        var request = new GetCouncilorsRequest
        {
            Page = page,
            PageSize = pageSize,
            SearchText = searchText,
        };

        return await GetCouncilorsAsync(request);
    }

    public async Task<PagedResult<List<PublicDocumentDto>>?> GetRegulationsAsync(int page = 1, int pageSize = 10, string? searchText = null)
    {
        var request = new GetDocumentsRequest
        {
            Page = page,
            PageSize = pageSize,
            SearchText = searchText,
        };

        return await GetRegulationsAsync(request);
    }

    public async Task<PagedResult<List<PublicDocumentDto>>?> GetRegulationsAsync(GetDocumentsRequest request)
    {
        try
        {
            var queryString = ToQueryString(request);
            var response = await _httpClient.GetAsync($"/api/documents/regulations{queryString}");

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<PagedResult<List<PublicDocumentDto>>>();
            }

            _logger.LogWarning("Error fetching regulations: {StatusCode}", response.StatusCode);
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching regulations");
            return null;
        }
    }

    public async Task<PagedResult<List<PublicDocumentDto>>?> GetResolutionsAsync(int page = 1, int pageSize = 10, string? searchText = null)
    {
        var request = new GetDocumentsRequest
        {
            Page = page,
            PageSize = pageSize,
            SearchText = searchText,
        };

        return await GetResolutionsAsync(request);
    }

    public async Task<PagedResult<List<PublicDocumentDto>>?> GetResolutionsAsync(GetDocumentsRequest request)
    {
        try
        {
            var queryString = ToQueryString(request);
            var response = await _httpClient.GetAsync($"/api/documents/resolutions{queryString}");

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<PagedResult<List<PublicDocumentDto>>>();
            }

            _logger.LogWarning("Error fetching resolutions: {StatusCode}", response.StatusCode);
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching resolutions");
            return null;
        }
    }

    public async Task<PagedResult<List<PublicDocumentDto>>?> GetDocumentsAsync(int page = 1, int pageSize = 10, string? searchText = null)
    {
        var request = new GetDocumentsRequest
        {
            Page = page,
            PageSize = pageSize,
            SearchText = searchText,
        };

        return await GetDocumentsAsync(request);
    }

    public async Task<PagedResult<List<PublicDocumentDto>>?> GetDocumentsAsync(GetDocumentsRequest request)
    {
        try
        {
            var queryString = ToQueryString(request);
            var response = await _httpClient.GetAsync($"/api/documents{queryString}");

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<PagedResult<List<PublicDocumentDto>>>();
            }

            _logger.LogWarning("Error fetching documents: {StatusCode}", response.StatusCode);
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching documents");
            return null;
        }
    }

    public async Task<Stream?> DownloadDocumentAsync(Guid documentId)
    {
        try
        {
            var response = await _httpClient.GetAsync($"/api/documents/download/{documentId}");

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadAsStreamAsync();
            }

            _logger.LogWarning("Error downloading document {DocumentId}: {StatusCode}", documentId, response.StatusCode);
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error downloading document {DocumentId}", documentId);
            return null;
        }
    }

   
    private static string ToQueryString(GetDocumentsRequest request)
    {
        var queryParams = new List<string>();

        if (request.Page != 1) queryParams.Add($"page={request.Page}");
        if (request.PageSize != 10) queryParams.Add($"pageSize={request.PageSize}");
        if (!string.IsNullOrEmpty(request.SearchText)) queryParams.Add($"searchText={Uri.EscapeDataString(request.SearchText)}");
        if (!string.IsNullOrEmpty(request.SortBy)) queryParams.Add($"sortBy={Uri.EscapeDataString(request.SortBy)}");
        if (request.SortDescending.HasValue) queryParams.Add($"sortDescending={request.SortDescending.Value}");

        return queryParams.Any() ? $"?{string.Join("&", queryParams)}" : "";
    }
    public async Task<string?> GetDocumentDownloadUrl(Guid documentId)
    {
        var baseUrl = GetBaseUrl();
        return await Task.FromResult<string?>($"{baseUrl}/api/documents/download/{documentId}");
    }

    public async Task<string?> GetDocumentViewUrl(Guid documentId)
    {
        var baseUrl = GetBaseUrl();
        return await Task.FromResult<string?>($"{baseUrl}/api/documents/view/{documentId}");
    }

    public async Task<Result<Guid>?> CreateContactMessageAsync(CreateContactMessageRequest request)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("/api/contact-messages", request);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<Result<Guid>>();
            }

            _logger.LogWarning("Error creating contact message: {StatusCode}", response.StatusCode);

            // Intentar leer el error de la respuesta
            var errorContent = await response.Content.ReadAsStringAsync();
            _logger.LogWarning("Error response: {ErrorContent}", errorContent);

            return Result<Guid>.Error($"Error al enviar el mensaje: {response.StatusCode}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating contact message");
            return Result<Guid>.Error($"Error de conexión: {ex.Message}");
        }
    }
    private string GetBaseUrl()
    {
        // Prioridad: Configuración explícita > HttpClient BaseAddress
        if (!string.IsNullOrEmpty(_apiBaseUrl))
        {
            return _apiBaseUrl.TrimEnd('/');
        }

        // Fallback: Usar la URL actual (puede no ser la del API)
        var currentUri = new Uri(_navigationManager.BaseUri);
        return $"{currentUri.Scheme}://{currentUri.Authority}";
    }
}
