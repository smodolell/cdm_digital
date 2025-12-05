using Ardalis.Result;
using CDM.Web.Client.Services;
using CDM.Web.Client.Services.DTOs;
using System.Net.Http.Json;

public class NewsService : INewsService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<NewsService> _logger;

    public NewsService(HttpClient httpClient, ILogger<NewsService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<PagedResult<List<NewsListItemDto>>?> GetNewsAsync(GetNewsRequest request)
    {
        try
        {
            var queryString = ToQueryString(request);
            var response = await _httpClient.GetAsync($"/api/news{queryString}");

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<PagedResult<List<NewsListItemDto>>>();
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

    public async Task<PagedResult<List<NewsListItemDto>>?> GetNewsAsync(
        int page = 1,
        int pageSize = 10,
        string sortColumn = "Title",
        bool sortDescending = false,
        NewsState? state = null,
        string? searchText = null,
        DateTime? createdFrom = null,
        DateTime? createdTo = null)
    {
        var request = new GetNewsRequest
        {
            Page = page,
            PageSize = pageSize,
            SortColumn = sortColumn,
            SortDescending = sortDescending,
            State = state,
            SearchText = searchText,
            CreatedFrom = createdFrom,
            CreatedTo = createdTo
        };

        return await GetNewsAsync(request);
    }

    private static string ToQueryString(GetNewsRequest request)
    {
        var queryParams = new List<string>();

        if (request.Page != 1) queryParams.Add($"page={request.Page}");
        if (request.PageSize != 10) queryParams.Add($"pageSize={request.PageSize}");
        if (request.SortColumn != "Title") queryParams.Add($"sortColumn={Uri.EscapeDataString(request.SortColumn)}");
        if (request.SortDescending) queryParams.Add($"sortDescending=true");
        if (request.State.HasValue) queryParams.Add($"state={request.State}");
        if (!string.IsNullOrEmpty(request.SearchText)) queryParams.Add($"searchText={Uri.EscapeDataString(request.SearchText)}");
        if (request.CreatedFrom.HasValue) queryParams.Add($"createdFrom={request.CreatedFrom.Value:yyyy-MM-dd}");
        if (request.CreatedTo.HasValue) queryParams.Add($"createdTo={request.CreatedTo.Value:yyyy-MM-dd}");

        return queryParams.Any() ? $"?{string.Join("&", queryParams)}" : "";
    }
}
