using CDM.Domain.Enums;
using Microsoft.AspNetCore.Components.Forms;

namespace CDM.Application.Common.Interfaces;

public interface IImageProcessingService
{
    Task<string> ProcessPersonImageAsync(IBrowserFile image, PersonType type);

    Task<string> ProcessPoliticalBlocLogoAsync(IBrowserFile logo);
}