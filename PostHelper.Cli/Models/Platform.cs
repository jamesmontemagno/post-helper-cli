namespace PostHelper.Cli.Models;

/// <summary>
/// Represents different social media platforms with character limits.
/// </summary>
public enum Platform
{
    Twitter = 0,
    Bluesky = 1,
    Mastodon = 2,
    Threads = 3,
    LinkedIn = 4,
    Facebook = 5,
    Custom = 6
}

/// <summary>
/// Helper extension methods for Platform.
/// </summary>
public static class PlatformExtensions
{
    /// <summary>
    /// Gets the default character limit for a platform.
    /// </summary>
    public static int GetDefaultLimit(this Platform platform)
    {
        return platform switch
        {
            Platform.Twitter => 280,
            Platform.Bluesky => 300,
            Platform.Mastodon => 500,
            Platform.Threads => 500,
            Platform.LinkedIn => 3000,
            Platform.Facebook => 63206,
            Platform.Custom => 0,
            _ => 0
        };
    }

    /// <summary>
    /// Gets a friendly display name for the platform.
    /// </summary>
    public static string GetDisplayName(this Platform platform)
    {
        return platform switch
        {
            Platform.Twitter => "𝕏 Twitter",
            Platform.Bluesky => "🦋 Bluesky",
            Platform.Mastodon => "🐘 Mastodon",
            Platform.Threads => "📱 Threads",
            Platform.LinkedIn => "💼 LinkedIn",
            Platform.Facebook => "📘 Facebook",
            Platform.Custom => "✏️ Custom",
            _ => "Unknown"
        };
    }
}
