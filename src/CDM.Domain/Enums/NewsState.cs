using System.ComponentModel;

namespace CDM.Domain.Enums;

public enum NewsState
{
    [Description("Borrador")]
    Draft,
    [Description("Publicada")]
    Published,
    [Description("Archivada")]
    Filed

}
