using System.ComponentModel;

namespace CDM.Web.Client.Services.DTOs;

public enum NewsState
{
    [Description("Borrador")]
    Draft,
    [Description("Publicada")]
    Published,
    [Description("Archivada")]
    Filed

}
