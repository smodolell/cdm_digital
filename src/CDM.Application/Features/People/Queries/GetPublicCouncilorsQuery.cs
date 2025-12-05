using CDM.Application.Features.People.DTOs;

namespace CDM.Application.Features.People.Queries;

public class GetPublicCouncilorsQuery : IQuery<PagedResult<List<PublicCouncilorDto>>>
{

    private int _page = 1;
    private int _pageSize = 10;

    public int Page
    {
        get => _page;
        set => _page = value < 1 ? 1 : value;
    }

    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = value switch
        {
            < 1 => 10,
            > 100 => 100,
            _ => value
        };
    }

    

    public string? SearchText { get; set; }

    
    public int? PoliticalBlocId { get; set; } // Filtro específico para concejales


}
