namespace PostHelper.Cli.Models;

/// <summary>
/// User settings that persist between sessions.
/// </summary>
public class UserSettings
{
    public TweetStyle Style { get; set; } = TweetStyle.Professional;
    public EmojiLevel EmojiLevel { get; set; } = EmojiLevel.Default;
    public string? PreferredModel { get; set; }
}
