namespace CDM.Application.Common.Interfaces;

public interface IImageService
{
    Task<string?> ConvertImageToBase64Async(string imagePath);
    string GetImageContentType(string imagePath);
}