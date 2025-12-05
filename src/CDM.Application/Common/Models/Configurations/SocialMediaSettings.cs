namespace CDM.Application.Common.Models.Configurations;

public class SocialMediaSettings
{
    public int UpdateIntervalMinutes { get; set; } = 30;
    public int MaxPostsPerPlatform { get; set; } = 10;
    public int CacheDurationMinutes { get; set; } = 15;
}