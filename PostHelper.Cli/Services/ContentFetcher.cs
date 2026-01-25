using System.Text.RegularExpressions;
using Spectre.Console;

namespace PostHelper.Cli.Services;

/// <summary>
/// Fetches and extracts readable content from URLs.
/// </summary>
public static class ContentFetcher
{
    private static readonly HttpClient HttpClient = new()
    {
        Timeout = TimeSpan.FromSeconds(30),
        DefaultRequestHeaders =
        {
            {
                "User-Agent",
                "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36"
            }
        }
    };

    /// <summary>
    /// Fetches content from a URL and extracts readable text.
    /// </summary>
    public static async Task<string?> FetchAndExtractAsync(string url)
    {
        try
        {
            if (!Uri.IsWellFormedUriString(url, UriKind.Absolute))
            {
                AnsiConsole.MarkupLine("[red]Invalid URL format.[/]");
                return null;
            }

            var html = await HttpClient.GetStringAsync(url);
            var text = ExtractReadableText(html);

            if (string.IsNullOrWhiteSpace(text))
            {
                AnsiConsole.MarkupLine("[red]Could not extract content from URL.[/]");
                return null;
            }

            return text;
        }
        catch (HttpRequestException ex)
        {
            AnsiConsole.MarkupLine($"[red]Failed to fetch URL: {ex.Message}[/]");
            return null;
        }
        catch (Exception ex)
        {
            AnsiConsole.MarkupLine($"[red]Error fetching content: {ex.Message}[/]");
            return null;
        }
    }

    /// <summary>
    /// Extracts readable text from HTML content.
    /// </summary>
    private static string ExtractReadableText(string html)
    {
        // Remove script and style elements
        var text = Regex.Replace(html, @"<script[^>]*>.*?</script>", "", RegexOptions.IgnoreCase | RegexOptions.Singleline);
        text = Regex.Replace(text, @"<style[^>]*>.*?</style>", "", RegexOptions.IgnoreCase | RegexOptions.Singleline);

        // Remove all HTML tags
        text = Regex.Replace(text, @"<[^>]+>", " ");

        // Decode HTML entities
        text = System.Net.WebUtility.HtmlDecode(text);

        // Clean up whitespace
        text = Regex.Replace(text, @"\s+", " ");
        text = text.Trim();

        // Limit to first 2000 characters for summarization
        if (text.Length > 2000)
            text = text[..2000];

        return text;
    }
}
