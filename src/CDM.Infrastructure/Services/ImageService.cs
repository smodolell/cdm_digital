using CDM.Application.Common.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;

namespace CDM.Infrastructure.Services;
public class ImageService : IImageService
{
    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<ImageService> _logger;

    public ImageService(IWebHostEnvironment environment, ILogger<ImageService> logger)
    {
        _environment = environment;
        _logger = logger;
    }

    public async Task<string?> ConvertImageToBase64Async(string imagePath)
    {
        try
        {
            if (string.IsNullOrEmpty(imagePath))
                return null;

            // Remover el '/' inicial si existe
            var cleanPath = imagePath.TrimStart('/');
            var fullPath = Path.Combine(_environment.WebRootPath, cleanPath);

            if (!File.Exists(fullPath))
            {
                _logger.LogWarning("Archivo de imagen no encontrado: {Path}", fullPath);
                return null;
            }

            var imageBytes = await File.ReadAllBytesAsync(fullPath);
            var contentType = GetImageContentType(imagePath);

            return $"data:{contentType};base64,{Convert.ToBase64String(imageBytes)}";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al convertir imagen a Base64: {Path}", imagePath);
            return null;
        }
    }

    public string GetImageContentType(string imagePath)
    {
        var extension = Path.GetExtension(imagePath).ToLowerInvariant();
        return extension switch
        {
            ".jpg" or ".jpeg" => "image/jpeg",
            ".png" => "image/png",
            ".gif" => "image/gif",
            ".webp" => "image/webp",
            _ => "application/octet-stream"
        };
    }
}
