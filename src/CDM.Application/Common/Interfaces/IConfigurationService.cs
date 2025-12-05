using Ardalis.Result;
using CDM.Application.Common.Models.Configurations;

namespace CDM.Application.Common.Interfaces;

public interface IConfigurationService
{
    Task<JwtConfig> GetJwtConfigAsync();
    Task<Result> SaveJwtConfigAsync(JwtConfig config);
    Task InitializeDefaultSettingsAsync();

    Task<EmailConfig> GetEmailConfigAsync();

    Task<Result> SaveEmailConfigAsync(EmailConfig config);

    Task<Dictionary<string, string>> GetAllSettingsAsync();


    // Nuevos métodos para redes sociales
    Task<FacebookConfig> GetFacebookConfigAsync();
    Task<Result> SaveFacebookConfigAsync(FacebookConfig config);

    Task<TwitterConfig> GetTwitterConfigAsync();
    Task<Result> SaveTwitterConfigAsync(TwitterConfig config);

    Task<InstagramConfig> GetInstagramConfigAsync();
    Task<Result> SaveInstagramConfigAsync(InstagramConfig config);

    Task<YouTubeConfig> GetYouTubeConfigAsync();
    Task<Result> SaveYouTubeConfigAsync(YouTubeConfig config);

}
