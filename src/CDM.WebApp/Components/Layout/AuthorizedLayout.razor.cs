using Microsoft.AspNetCore.Components;

namespace CDM.WebApp.Components.Layout;

public partial class AuthorizedLayout
{
    [Parameter] public RenderFragment? Child { get; set; }
}
