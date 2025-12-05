using Ardalis.Result;
using CDM.Application.Features.News.DTOs;
using CDM.Application.Features.News.Queries;
using CDM.WebApp.Models.News;
using LiteBus.Queries.Abstractions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CDM.WebApp.Controllers;

[Route("api/news")]
[ApiController]
public class NewsController : ControllerBase
{
    private readonly IQueryMediator _queryMediator;

    public NewsController(IQueryMediator queryMediator)
    {
        _queryMediator = queryMediator;
    }
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<List<NewsListItemDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResult<List<NewsListItemDto>>>> GetNews(
          [FromQuery] GetNewsRequest request)
    {
        try
        {
            var query = new GetNewsQuery
            {
                Page = request.Page,
                PageSize = request.PageSize,
                SortColumn = request.SortColumn,
                SortDescending = request.SortDescending,
                State = request.State,
                SearchText = request.SearchText,
                CreatedFrom = request.CreatedFrom,
                CreatedTo = request.CreatedTo
            };

            var result = await _queryMediator.QueryAsync(query);
            return Ok(result);
        }
        catch (Exception ex)
        {
            // Log the exception
            return BadRequest(new { error = ex.Message });
        }
    }
}
