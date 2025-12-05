using CDM.Application.Common.Interfaces;
using CDM.Domain.Enums;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;

namespace CDM.Infrastructure.Services;

public class ImageProcessingService : IImageProcessingService
{
    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<ImageProcessingService> _logger;

    public ImageProcessingService(IWebHostEnvironment environment, ILogger<ImageProcessingService> logger)
    {
        _environment = environment;
        _logger = logger;
    }

    public async Task<string> ProcessPoliticalBlocLogoAsync(IBrowserFile logo)
    {
        try
        {
            var fileName = $"bloc_{Guid.NewGuid()}{Path.GetExtension(logo.Name)}";
            var uploadPath = "uploads/political-blocs/";
            var fullPath = Path.Combine(_environment.WebRootPath, uploadPath, fileName);

            Directory.CreateDirectory(Path.GetDirectoryName(fullPath));

            // **SOLUCIÓN BLAZOR: Usar OpenReadStream de IBrowserFile directamente**
            await using var stream = logo.OpenReadStream(maxAllowedSize: 10 * 1024 * 1024); // 10MB max
            using var image = await Image.LoadAsync(stream);

            image.Mutate(x => x.Resize(new ResizeOptions
            {
                Size = new Size(200, 200),
                Mode = ResizeMode.Max
            }));

            await image.SaveAsync(fullPath);
            return $"/{uploadPath}{fileName}";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al procesar logo del bloque político");
            throw;
        }
    }

    public async Task<string> ProcessPersonImageAsync(IBrowserFile image, PersonType type)
    {
        try
        {
            var fileName = $"{Guid.NewGuid()}_{image.Name}";
            var uploadPath = type == PersonType.Authority ? "uploads/authorities/" : "uploads/councilors/";
            var fullPath = Path.Combine(_environment.WebRootPath, uploadPath, fileName);

            Directory.CreateDirectory(Path.GetDirectoryName(fullPath));

            await using var stream = image.OpenReadStream(maxAllowedSize: 10 * 1024 * 1024);
            using var img = await Image.LoadAsync(stream);

            var targetSize = type == PersonType.Authority ? new Size(400, 500) : new Size(350, 450);
            img.Mutate(x => x.Resize(new ResizeOptions
            {
                Size = targetSize,
                Mode = ResizeMode.Crop
            }));

            await img.SaveAsync(fullPath);
            return $"/{uploadPath}{fileName}";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al procesar imagen para tipo: {PersonType}", type);
            throw;
        }
    }
}