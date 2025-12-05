using Ardalis.Result;
using CDM.Application.Common.Interfaces;
using CDM.Application.Common.Models.Configurations;
using CDM.Domain.Common.Interfaces;
using CDM.Domain.Entities;
using CDM.Infrastructure.Constants;
using System.Security.Cryptography;

namespace CDM.Infrastructure.Services;

public class ConfigurationService : IConfigurationService
{
    private readonly IUnitOfWork _unitOfWork;

    public ConfigurationService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<JwtConfig> GetJwtConfigAsync()
    {
        var issuer = await GetSettingValueAsync(JwtConstant.JwtIssuer);
        var audience = await GetSettingValueAsync(JwtConstant.JwtAudience);
        var privateKey = await GetSettingValueAsync(JwtConstant.JwtSigningRsaPrivateKey);
        var publicKey = await GetSettingValueAsync(JwtConstant.JwtSigningRsaPublicKey);
        var expireMinutes = await GetSettingValueAsync(JwtConstant.JwtExpireMinutes);

        return new JwtConfig
        {
            Issuer = issuer,
            Audience = audience,
            PrivateKey = privateKey,
            PublicKey = publicKey,
            ExpireMinutes = int.Parse(expireMinutes)
        };
    }

    private async Task<string> GetSettingValueAsync(string key)
    {
        var setting = await _unitOfWork.Settings.GetByKeyAsync(key);
        return setting?.Value ?? throw new InvalidOperationException($"Setting '{key}' not found");
    }

    public async Task InitializeDefaultSettingsAsync()
    {
        await InitializeJwtSettingsAsync();
        await InitializeEmailSettingsAsync();
        await InitializeSocialMediaSettingsAsync(); // Nuevo
        await _unitOfWork.SaveChangesAsync();
    }

    private async Task InitializeJwtSettingsAsync()
    {
        var rsa = RSA.Create();

        var defaultSettings = new[]
        {
            new { Key = JwtConstant.JwtIssuer, Value = "CDM", IsEncrypted = false },
            new { Key = JwtConstant.JwtAudience, Value = "CDMAudience", IsEncrypted = false },
            new { Key = JwtConstant.JwtSigningRsaPrivateKey, Value = Convert.ToBase64String(rsa.ExportRSAPrivateKey()), IsEncrypted = true },
            new { Key = JwtConstant.JwtSigningRsaPublicKey, Value = Convert.ToBase64String(rsa.ExportRSAPublicKey()), IsEncrypted = false },
            new { Key = JwtConstant.JwtExpireMinutes, Value = "60", IsEncrypted = false }
        };

        foreach (var defaultSetting in defaultSettings)
        {
            var exists = await _unitOfWork.Settings.KeyExistsAsync(defaultSetting.Key);
            if (!exists)
            {
                var setting = Setting.Create(
                    Guid.NewGuid(),
                    defaultSetting.Key,
                    defaultSetting.Value,
                    $"Default {defaultSetting.Key}",
                    defaultSetting.IsEncrypted);

                await _unitOfWork.Settings.AddAsync(setting);
            }
        }
    }

    private async Task InitializeEmailSettingsAsync()
    {
        var defaultEmailSettings = new[]
        {
            new { Key = EmailConstants.SmtpServer, Value = "smtp.gmail.com", IsEncrypted = false },
            new { Key = EmailConstants.SmtpPort, Value = "587", IsEncrypted = false },
            new { Key = EmailConstants.FromAddress, Value = "noreply@CDM.com", IsEncrypted = false },
            new { Key = EmailConstants.FromAddressTitle, Value = "CDM System", IsEncrypted = false },
            new { Key = EmailConstants.SmtpUsername, Value = "your-email@gmail.com", IsEncrypted = false },
            new { Key = EmailConstants.SmtpPassword, Value = "your-app-password", IsEncrypted = true }
        };

        foreach (var defaultSetting in defaultEmailSettings)
        {
            var exists = await _unitOfWork.Settings.KeyExistsAsync(defaultSetting.Key);
            if (!exists)
            {
                var setting = Setting.Create(
                    Guid.NewGuid(),
                    defaultSetting.Key,
                    defaultSetting.Value,
                    $"Default {defaultSetting.Key}",
                    defaultSetting.IsEncrypted);

                await _unitOfWork.Settings.AddAsync(setting);
            }
        }
    }

    private async Task InitializeSocialMediaSettingsAsync()
    {
        var defaultSocialMediaSettings = new[]
        {
            // Facebook
            new { Key = SocialMediaConstants.FacebookAppId, Value = "", IsEncrypted = false },
            new { Key = SocialMediaConstants.FacebookAppSecret, Value = "", IsEncrypted = true },
            new { Key = SocialMediaConstants.FacebookAccessToken, Value = "", IsEncrypted = true },
            new { Key = SocialMediaConstants.FacebookPageId, Value = "", IsEncrypted = false },
            
            // Twitter
            new { Key = SocialMediaConstants.TwitterConsumerKey, Value = "", IsEncrypted = false },
            new { Key = SocialMediaConstants.TwitterConsumerSecret, Value = "", IsEncrypted = true },
            new { Key = SocialMediaConstants.TwitterAccessToken, Value = "", IsEncrypted = true },
            new { Key = SocialMediaConstants.TwitterAccessTokenSecret, Value = "", IsEncrypted = true },
            new { Key = SocialMediaConstants.TwitterUsername, Value = "", IsEncrypted = false },
            
            // Instagram
            new { Key = SocialMediaConstants.InstagramAppId, Value = "", IsEncrypted = false },
            new { Key = SocialMediaConstants.InstagramAppSecret, Value = "", IsEncrypted = true },
            new { Key = SocialMediaConstants.InstagramAccessToken, Value = "", IsEncrypted = true },
            new { Key = SocialMediaConstants.InstagramUserId, Value = "", IsEncrypted = false },
            
            // YouTube
            new { Key = SocialMediaConstants.YouTubeApiKey, Value = "", IsEncrypted = true },
            new { Key = SocialMediaConstants.YouTubeChannelId, Value = "", IsEncrypted = false },
            
            // Configuración general
            new { Key = SocialMediaConstants.UpdateIntervalMinutes, Value = "30", IsEncrypted = false },
            new { Key = SocialMediaConstants.MaxPostsPerPlatform, Value = "10", IsEncrypted = false },
            new { Key = SocialMediaConstants.CacheDurationMinutes, Value = "15", IsEncrypted = false }
        };

        foreach (var defaultSetting in defaultSocialMediaSettings)
        {
            var exists = await _unitOfWork.Settings.KeyExistsAsync(defaultSetting.Key);
            if (!exists)
            {
                var setting = Setting.Create(
                    Guid.NewGuid(),
                    defaultSetting.Key,
                    defaultSetting.Value,
                    $"Default {defaultSetting.Key}",
                    defaultSetting.IsEncrypted);

                await _unitOfWork.Settings.AddAsync(setting);
            }
        }
    }

    public async Task<EmailConfig> GetEmailConfigAsync()
    {
        var smtpServer = await GetSettingValueAsync(EmailConstants.SmtpServer);
        var smtpPort = await GetSettingValueAsync(EmailConstants.SmtpPort);
        var fromAddress = await GetSettingValueAsync(EmailConstants.FromAddress);
        var fromAddressTitle = await GetSettingValueAsync(EmailConstants.FromAddressTitle);
        var smtpUsername = await GetSettingValueAsync(EmailConstants.SmtpUsername);
        var smtpPassword = await GetSettingValueAsync(EmailConstants.SmtpPassword);

        return new EmailConfig
        {
            SmtpServer = smtpServer,
            SmtpPort = Convert.ToInt32(smtpPort),
            FromAddress = fromAddress,
            FromAddressTitle = fromAddressTitle,
            SmtpUsername = smtpUsername,
            SmtpPassword = smtpPassword
        };
    }

    public async Task<Result> SaveEmailConfigAsync(EmailConfig config)
    {
        try
        {
            await UpdateSettingAsync(EmailConstants.SmtpServer, config.SmtpServer);
            await UpdateSettingAsync(EmailConstants.SmtpPort, config.SmtpPort.ToString());
            await UpdateSettingAsync(EmailConstants.FromAddress, config.FromAddress);
            await UpdateSettingAsync(EmailConstants.FromAddressTitle, config.FromAddressTitle);
            await UpdateSettingAsync(EmailConstants.SmtpUsername, config.SmtpUsername);
            await UpdateSettingAsync(EmailConstants.SmtpPassword, config.SmtpPassword, true);

            await _unitOfWork.SaveChangesAsync();

            return Result.SuccessWithMessage("Email configuration updated successfully");
        }
        catch (Exception ex)
        {
            return Result.Error($"Error saving email configuration: {ex.Message}");
        }
    }

    public async Task<Result> SaveJwtConfigAsync(JwtConfig config)
    {
        try
        {
            await UpdateSettingAsync(JwtConstant.JwtIssuer, config.Issuer);
            await UpdateSettingAsync(JwtConstant.JwtAudience, config.Audience);
            await UpdateSettingAsync(JwtConstant.JwtExpireMinutes, config.ExpireMinutes.ToString());

            if (!string.IsNullOrEmpty(config.PrivateKey))
            {
                await UpdateSettingAsync(JwtConstant.JwtSigningRsaPrivateKey, config.PrivateKey, true);
            }

            if (!string.IsNullOrEmpty(config.PublicKey))
            {
                await UpdateSettingAsync(JwtConstant.JwtSigningRsaPublicKey, config.PublicKey);
            }

            await _unitOfWork.SaveChangesAsync();

            return Result.SuccessWithMessage("JWT configuration updated successfully");
        }
        catch (Exception ex)
        {
            return Result.Error($"Error saving JWT configuration: {ex.Message}");
        }
    }

    // NUEVOS MÉTODOS PARA REDES SOCIALES

    public async Task<FacebookConfig> GetFacebookConfigAsync()
    {
        try
        {
            return new FacebookConfig
            {
                AppId = await GetSettingValueAsync(SocialMediaConstants.FacebookAppId),
                AppSecret = await GetSettingValueAsync(SocialMediaConstants.FacebookAppSecret),
                AccessToken = await GetSettingValueAsync(SocialMediaConstants.FacebookAccessToken),
                PageId = await GetSettingValueAsync(SocialMediaConstants.FacebookPageId)
            };
        }
        catch (InvalidOperationException)
        {
            // Retornar configuración vacía si no existe
            return new FacebookConfig();
        }
    }

    public async Task<Result> SaveFacebookConfigAsync(FacebookConfig config)
    {
        try
        {
            await UpdateSettingAsync(SocialMediaConstants.FacebookAppId, config.AppId);
            await UpdateSettingAsync(SocialMediaConstants.FacebookAppSecret, config.AppSecret, true);
            await UpdateSettingAsync(SocialMediaConstants.FacebookAccessToken, config.AccessToken, true);
            await UpdateSettingAsync(SocialMediaConstants.FacebookPageId, config.PageId);

            await _unitOfWork.SaveChangesAsync();

            return Result.SuccessWithMessage("Facebook configuration updated successfully");
        }
        catch (Exception ex)
        {
            return Result.Error($"Error saving Facebook configuration: {ex.Message}");
        }
    }

    public async Task<TwitterConfig> GetTwitterConfigAsync()
    {
        try
        {
            return new TwitterConfig
            {
                ConsumerKey = await GetSettingValueAsync(SocialMediaConstants.TwitterConsumerKey),
                ConsumerSecret = await GetSettingValueAsync(SocialMediaConstants.TwitterConsumerSecret),
                AccessToken = await GetSettingValueAsync(SocialMediaConstants.TwitterAccessToken),
                AccessTokenSecret = await GetSettingValueAsync(SocialMediaConstants.TwitterAccessTokenSecret),
                Username = await GetSettingValueAsync(SocialMediaConstants.TwitterUsername)
            };
        }
        catch (InvalidOperationException)
        {
            return new TwitterConfig();
        }
    }

    public async Task<Result> SaveTwitterConfigAsync(TwitterConfig config)
    {
        try
        {
            await UpdateSettingAsync(SocialMediaConstants.TwitterConsumerKey, config.ConsumerKey);
            await UpdateSettingAsync(SocialMediaConstants.TwitterConsumerSecret, config.ConsumerSecret, true);
            await UpdateSettingAsync(SocialMediaConstants.TwitterAccessToken, config.AccessToken, true);
            await UpdateSettingAsync(SocialMediaConstants.TwitterAccessTokenSecret, config.AccessTokenSecret, true);
            await UpdateSettingAsync(SocialMediaConstants.TwitterUsername, config.Username);

            await _unitOfWork.SaveChangesAsync();

            return Result.SuccessWithMessage("Twitter configuration updated successfully");
        }
        catch (Exception ex)
        {
            return Result.Error($"Error saving Twitter configuration: {ex.Message}");
        }
    }

    public async Task<InstagramConfig> GetInstagramConfigAsync()
    {
        try
        {
            return new InstagramConfig
            {
                AppId = await GetSettingValueAsync(SocialMediaConstants.InstagramAppId),
                AppSecret = await GetSettingValueAsync(SocialMediaConstants.InstagramAppSecret),
                AccessToken = await GetSettingValueAsync(SocialMediaConstants.InstagramAccessToken),
                UserId = await GetSettingValueAsync(SocialMediaConstants.InstagramUserId)
            };
        }
        catch (InvalidOperationException)
        {
            return new InstagramConfig();
        }
    }

    public async Task<Result> SaveInstagramConfigAsync(InstagramConfig config)
    {
        try
        {
            await UpdateSettingAsync(SocialMediaConstants.InstagramAppId, config.AppId);
            await UpdateSettingAsync(SocialMediaConstants.InstagramAppSecret, config.AppSecret, true);
            await UpdateSettingAsync(SocialMediaConstants.InstagramAccessToken, config.AccessToken, true);
            await UpdateSettingAsync(SocialMediaConstants.InstagramUserId, config.UserId);

            await _unitOfWork.SaveChangesAsync();

            return Result.SuccessWithMessage("Instagram configuration updated successfully");
        }
        catch (Exception ex)
        {
            return Result.Error($"Error saving Instagram configuration: {ex.Message}");
        }
    }

    public async Task<YouTubeConfig> GetYouTubeConfigAsync()
    {
        try
        {
            return new YouTubeConfig
            {
                ApiKey = await GetSettingValueAsync(SocialMediaConstants.YouTubeApiKey),
                ChannelId = await GetSettingValueAsync(SocialMediaConstants.YouTubeChannelId)
            };
        }
        catch (InvalidOperationException)
        {
            return new YouTubeConfig();
        }
    }

    public async Task<Result> SaveYouTubeConfigAsync(YouTubeConfig config)
    {
        try
        {
            await UpdateSettingAsync(SocialMediaConstants.YouTubeApiKey, config.ApiKey, true);
            await UpdateSettingAsync(SocialMediaConstants.YouTubeChannelId, config.ChannelId);

            await _unitOfWork.SaveChangesAsync();

            return Result.SuccessWithMessage("YouTube configuration updated successfully");
        }
        catch (Exception ex)
        {
            return Result.Error($"Error saving YouTube configuration: {ex.Message}");
        }
    }

    public async Task<SocialMediaSettings> GetSocialMediaSettingsAsync()
    {
        try
        {
            return new SocialMediaSettings
            {
                UpdateIntervalMinutes = int.Parse(await GetSettingValueAsync(SocialMediaConstants.UpdateIntervalMinutes)),
                MaxPostsPerPlatform = int.Parse(await GetSettingValueAsync(SocialMediaConstants.MaxPostsPerPlatform)),
                CacheDurationMinutes = int.Parse(await GetSettingValueAsync(SocialMediaConstants.CacheDurationMinutes))
            };
        }
        catch (InvalidOperationException)
        {
            return new SocialMediaSettings
            {
                UpdateIntervalMinutes = 30,
                MaxPostsPerPlatform = 10,
                CacheDurationMinutes = 15
            };
        }
    }

    public async Task<Result> SaveSocialMediaSettingsAsync(SocialMediaSettings settings)
    {
        try
        {
            await UpdateSettingAsync(SocialMediaConstants.UpdateIntervalMinutes, settings.UpdateIntervalMinutes.ToString());
            await UpdateSettingAsync(SocialMediaConstants.MaxPostsPerPlatform, settings.MaxPostsPerPlatform.ToString());
            await UpdateSettingAsync(SocialMediaConstants.CacheDurationMinutes, settings.CacheDurationMinutes.ToString());

            await _unitOfWork.SaveChangesAsync();

            return Result.SuccessWithMessage("Social media settings updated successfully");
        }
        catch (Exception ex)
        {
            return Result.Error($"Error saving social media settings: {ex.Message}");
        }
    }

    private async Task UpdateSettingAsync(string key, string value, bool isEncrypted = false)
    {
        var setting = await _unitOfWork.Settings.GetByKeyAsync(key);

        if (setting == null)
        {
            setting = Setting.Create(
                Guid.NewGuid(),
                key,
                value,
                $"Configuration for {key}",
                isEncrypted);

            await _unitOfWork.Settings.AddAsync(setting);
        }
        else
        {
            setting.UpdateValue(value, isEncrypted);
            await _unitOfWork.Settings.UpdateAsync(setting);
        }
    }

    public async Task<Dictionary<string, string>> GetAllSettingsAsync()
    {
        var settings = await _unitOfWork.Settings.GetAllAsync();
        return settings.ToDictionary(s => s.Key, s => s.Value);
    }
}