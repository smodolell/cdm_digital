using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Http;

namespace CDM.Application.Features.PoliticalBlocs.Commands;

public class UpdatePoliticalBlocCommand : ICommand<Result>
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public IBrowserFile? Logo { get; set; }
    public string? Color { get; set; }
    public bool Active { get; set; }
}
