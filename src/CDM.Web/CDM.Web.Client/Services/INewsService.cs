using Ardalis.Result;
using CDM.Web.Client.Services.DTOs;

namespace CDM.Web.Client.Services;
public interface INewsService
{
    Task<PagedResult<List<NewsListItemDto>>?> GetNewsAsync(GetNewsRequest request);
    Task<PagedResult<List<NewsListItemDto>>?> GetNewsAsync(
        int page = 1,
        int pageSize = 10,
        string sortColumn = "Title",
        bool sortDescending = false,
        NewsState? state = null,
        string? searchText = null,
        DateTime? createdFrom = null,
        DateTime? createdTo = null);
}
