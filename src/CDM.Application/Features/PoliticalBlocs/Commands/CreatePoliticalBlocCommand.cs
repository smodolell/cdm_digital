using Microsoft.AspNetCore.Components.Forms;

namespace CDM.Application.Features.PoliticalBlocs.Commands;

public class CreatePoliticalBlocCommand : ICommand<Result<int>>
{
    public string Name { get; set; } = string.Empty;
    public IBrowserFile? Logo { get; set; }
    public string Color { get; set; } = "#FFFFFF";
    public bool Active { get; set; } = true;
}
