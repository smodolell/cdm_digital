using Ardalis.Result;
using CDM.Application.Features.People.Queries;
using CDM.Application.Features.People.DTOs;
using CDM.WebApp.Models.Members;
using LiteBus.Queries.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace CDM.WebApp.Controllers;

[Route("api/members")]
[ApiController]
public class MembersController : ControllerBase
{
    private readonly IQueryMediator _queryMediator;

    public MembersController(IQueryMediator queryMediator)
    {
        _queryMediator = queryMediator;
    }

    [HttpGet("authorities")]
    [ProducesResponseType(typeof(PagedResult<List<AuthorityListItemDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResult<List<AuthorityListItemDto>>>> GetAuthorities(
          [FromQuery] GetAuthoritiesRequest request)
    {
        try
        {
            var query = new GetPublicAuthoritiesQuery
            {
                Page = request.Page,
                PageSize = request.PageSize,
                SearchText = request.SearchText,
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

    [HttpGet("councilors")]
    [ProducesResponseType(typeof(PagedResult<List<CouncilorListItemDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResult<List<CouncilorListItemDto>>>> GetCouncilors(
      [FromQuery] GetCouncilorsRequest request)
    {
        try
        {
            var query = new GetPublicCouncilorsQuery
            {
                Page = request.Page,
                PageSize = request.PageSize,
                SearchText = request.SearchText,
                PoliticalBlocId = request.PoliticalBlocId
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
