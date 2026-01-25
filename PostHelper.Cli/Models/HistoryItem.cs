namespace PostHelper.Cli.Models;

/// <summary>
/// Represents a single tweet improvement record.
/// </summary>
public record HistoryItem(
    string Original,
    string Improved,
    TweetStyle Style,
    EmojiLevel EmojiLevel,
    string Model,
    DateTime Timestamp,
    int MaxLength = 280,
    Platform Platform = Platform.Twitter);

/// <summary>
/// Container for all history items.
/// </summary>
public class HistoryData
{
    public List<HistoryItem> Items { get; set; } = [];
}
