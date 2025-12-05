using CDM.Application.Common.Models;

namespace CDM.Application.Common.Interfaces;

public interface ISelectListService
{
    //Task<List<SelectListItemDto>> ProductState();
    //Task<List<SelectListItemDto>> Categories();
    Task<List<SelectListItemDto>> PoliticalBlocs();

}
