using CDM.WebApp.Services.Dtos;

namespace CDM.WebApp.Services;

public interface ILayoutService
{
    Task<HashSet<AccessPointDto>> GetMenu();
}
