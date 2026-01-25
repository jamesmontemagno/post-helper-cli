using GitHub.Copilot.SDK;
using PostHelper.Cli.Models;
using Spectre.Console;

namespace PostHelper.Cli.Services;

/// <summary>
/// Improves tweets using the GitHub Copilot SDK.
/// </summary>
public class TweetImprover : IAsyncDisposable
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

    public async Task<string?> ImproveAsync(string tweet, TweetStyle style, EmojiLevel emojiLevel, int maxLength = 280)
    {
        if (_session == null)
        {
            AnsiConsole.MarkupLine("[red]Session not initialized.[/]");
            return null;
        }

        var prompt = PromptBuilder.Build(tweet, style, emojiLevel, maxLength);

        try
        {
            var response = await _session.SendAndWaitAsync(new MessageOptions { Prompt = prompt });
#pragma warning disable CS8602 // Dereference of a possibly null reference
            if (response.Data is null)
#pragma warning restore CS8602
                return null;
                
            var content = response.Data.Content;
            if (string.IsNullOrEmpty(content))
                return null;

            var improvedTweet = content.Trim();

            // Remove quotes if the model wrapped the response
            if (improvedTweet.StartsWith('"') && improvedTweet.EndsWith('"'))
                improvedTweet = improvedTweet[1..^1];

            // Truncate if still over limit (safety net)
            if (improvedTweet.Length > maxLength)
                improvedTweet = improvedTweet[..(maxLength - 3)] + "...";

            return improvedTweet;
        }
        catch (Exception ex)
        {
            AnsiConsole.MarkupLine($"[red]Error improving tweet: {ex.Message}[/]");
            return null;
        }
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
