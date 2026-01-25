using GitHub.Copilot.SDK;
using PostHelper.Cli.Models;
using Spectre.Console;

namespace PostHelper.Cli.Services;

/// <summary>
/// Summarizes content and drafts tweets using the GitHub Copilot SDK.
/// </summary>
public class ContentSummarizer : IAsyncDisposable
{
    private CopilotClient? _client;
    private CopilotSession? _session;

    public async Task<bool> InitializeAsync(string model)
    {
        try
        {
            _client = new CopilotClient();
            await _client.StartAsync();

            _session = await _client.CreateSessionAsync(new SessionConfig
            {
                Model = model,
                Streaming = false
            });

            return true;
        }
        catch (Exception ex)
        {
            AnsiConsole.MarkupLine($"[red]Failed to initialize Copilot: {ex.Message}[/]");
            return false;
        }
    }

    /// <summary>
    /// Drafts a tweet from a URL (SDK will fetch content via tool calling).
    /// </summary>
    public async Task<string?> DraftFromUrlAsync(string url, TweetStyle style, EmojiLevel emojiLevel, int maxLength = 280, bool includeUrl = false)
    {
        if (_session == null)
        {
            AnsiConsole.MarkupLine("[red]Session not initialized.[/]");
            return null;
        }

        var prompt = BuildUrlDraftPrompt(url, style, emojiLevel, maxLength, includeUrl);

        try
        {
            var response = await _session.SendAndWaitAsync(new MessageOptions { Prompt = prompt });
#pragma warning disable CS8602 // Dereference of a possibly null reference
            if (response.Data is null)
#pragma warning restore CS8602
                return null;

            var draftTweet = response.Data.Content;
            if (string.IsNullOrEmpty(draftTweet))
                return null;

            draftTweet = draftTweet.Trim();

            // Remove quotes if wrapped
            if (draftTweet.StartsWith('"') && draftTweet.EndsWith('"'))
                draftTweet = draftTweet[1..^1];

            // Truncate if over limit
            if (draftTweet.Length > maxLength)
                draftTweet = draftTweet[..(maxLength - 3)] + "...";

            return draftTweet;
        }
        catch (Exception ex)
        {
            AnsiConsole.MarkupLine($"[red]Error drafting tweet: {ex.Message}[/]");
            return null;
        }
    }

    /// <summary>
    /// Summarizes content and drafts a tweet in one go.
    /// </summary>
    public async Task<string?> SummarizeAndDraftAsync(string content, TweetStyle style, EmojiLevel emojiLevel, int maxLength = 280, string? url = null, bool includeUrl = false)
    {
        if (_session == null)
        {
            AnsiConsole.MarkupLine("[red]Session not initialized.[/]");
            return null;
        }

        var prompt = BuildSummarizationPrompt(content, style, emojiLevel, maxLength, url, includeUrl);

        try
        {
            var response = await _session.SendAndWaitAsync(new MessageOptions { Prompt = prompt });
#pragma warning disable CS8602 // Dereference of a possibly null reference
            if (response.Data is null)
#pragma warning restore CS8602
                return null;

            var draftTweet = response.Data.Content;
            if (string.IsNullOrEmpty(draftTweet))
                return null;

            draftTweet = draftTweet.Trim();

            // Remove quotes if wrapped
            if (draftTweet.StartsWith('"') && draftTweet.EndsWith('"'))
                draftTweet = draftTweet[1..^1];

            // Truncate if over limit
            if (draftTweet.Length > maxLength)
                draftTweet = draftTweet[..(maxLength - 3)] + "...";

            return draftTweet;
        }
        catch (Exception ex)
        {
            AnsiConsole.MarkupLine($"[red]Error drafting tweet: {ex.Message}[/]");
            return null;
        }
    }

    /// <summary>
    /// Builds the prompt for drafting from a URL (SDK will fetch content).
    /// </summary>
    private static string BuildUrlDraftPrompt(string url, TweetStyle style, EmojiLevel emojiLevel, int maxLength, bool includeUrl)
    {
        var styleDescription = style switch
        {
            TweetStyle.Professional => "professional, polished, and authoritative",
            TweetStyle.Friendly => "warm, approachable, and conversational",
            TweetStyle.Hype => "exciting, energetic, and enthusiastic",
            _ => "professional"
        };

        var emojiGuidance = emojiLevel switch
        {
            EmojiLevel.Low => "Use minimal emojis (0-1 emoji maximum).",
            EmojiLevel.Default => "Use a balanced amount of emojis (1-3 emojis) where appropriate.",
            EmojiLevel.High => "Use emojis generously throughout (3-5 emojis) to add energy and visual appeal.",
            _ => "Use a balanced amount of emojis (1-3 emojis) where appropriate."
        };

        var urlInstruction = includeUrl
            ? $"Include the link at the end: {url}"
            : "Do NOT include the URL in the tweet.";

        return $"""
            You are a social media expert. Fetch and read the content from this URL, then draft an engaging tweet that summarizes the key point.

            URL: {url}

            Style: {styleDescription}
            Emoji guidance: {emojiGuidance}
            Character limit: {maxLength} characters
            URL handling: {urlInstruction}

            CRITICAL RULES:
            1. Use your web fetching tools to get the content from the URL first.
            2. The output MUST be {maxLength} characters or fewer.
            3. Output ONLY the tweet text - no explanations, quotes, or extra text.
            4. Capture the most compelling insight or takeaway from the content.
            5. Make it shareable and engaging.
            6. Use line breaks to improve readability when it makes sense.

            Draft tweet:
            """;
    }

    /// <summary>
    /// Builds the prompt for summarization and tweet drafting.
    /// </summary>
    private static string BuildSummarizationPrompt(string content, TweetStyle style, EmojiLevel emojiLevel, int maxLength, string? url = null, bool includeUrl = false)
    {
        var styleDescription = style switch
        {
            TweetStyle.Professional => "professional, polished, and authoritative",
            TweetStyle.Friendly => "warm, approachable, and conversational",
            TweetStyle.Hype => "exciting, energetic, and enthusiastic",
            _ => "professional"
        };

        var emojiGuidance = emojiLevel switch
        {
            EmojiLevel.Low => "Use minimal emojis (0-1 emoji maximum).",
            EmojiLevel.Default => "Use a balanced amount of emojis (1-3 emojis) where appropriate.",
            EmojiLevel.High => "Use emojis generously throughout (3-5 emojis) to add energy and visual appeal.",
            _ => "Use a balanced amount of emojis (1-3 emojis) where appropriate."
        };

        var urlInstruction = includeUrl && !string.IsNullOrWhiteSpace(url)
            ? $"Include the link at the end: {url}"
            : "Do NOT include the URL in the tweet.";

        return $"""
            You are a social media expert. Read the following content and draft an engaging tweet that summarizes the key point.

            Style: {styleDescription}
            Emoji guidance: {emojiGuidance}
            Character limit: {maxLength} characters
            URL handling: {urlInstruction}

            CRITICAL RULES:
            1. The output MUST be {maxLength} characters or fewer.
            2. Output ONLY the tweet text - no explanations, quotes, or extra text.
            3. Capture the most compelling insight or takeaway from the content.
            4. Make it shareable and engaging.
            5. Use line breaks to improve readability when it makes sense.

            Content:
            {content}

            Draft tweet:
            """;
    }

    public async ValueTask DisposeAsync()
    {
        if (_session != null)
            await _session.DisposeAsync();

        if (_client != null)
        {
            await _client.StopAsync();
            await _client.DisposeAsync();
        }

        GC.SuppressFinalize(this);
    }
}
