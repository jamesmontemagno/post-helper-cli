using Spectre.Console;
using PostHelper.Cli.Models;
using Refractored.GitHub.Copilot.SDK.Helpers;

namespace PostHelper.Cli.UI;

/// <summary>
/// Helper methods for Spectre.Console UI patterns.
/// </summary>
public static class ConsoleUI
{
    /// <summary>
    /// Shows the application header/banner with ASCII art.
    /// </summary>
    public static void ShowHeader(CliChecker.CopilotStatus? copilotStatus = null)
    {
        var asciiArt = @"
[blue]    ██████╗  ██████╗ ███████╗████████╗[/]
[blue]    ██╔══██╗██╔═══██╗██╔════╝╚══██╔══╝[/]
[cyan]    ██████╔╝██║   ██║███████╗   ██║   [/]
[cyan]    ██╔═══╝ ██║   ██║╚════██║   ██║   [/]
[magenta]    ██║     ╚██████╔╝███████║   ██║   [/]
[magenta]    ╚═╝      ╚═════╝ ╚══════╝   ╚═╝   [/]
[grey]        ╦ ╦┌─┐┬  ┌─┐┌─┐┬─┐[/]
[grey]        ╠═╣├┤ │  ├─┘├┤ ├┬┘[/]
[grey]        ╩ ╩└─┘┴─┘┴  └─┘┴└─[/]
";
        AnsiConsole.Markup(asciiArt);
        AnsiConsole.WriteLine();
        
        var rule = new Rule("[bold blue]✍️ Improve your posts with AI[/]")
        {
            Justification = Justify.Center,
            Style = Style.Parse("blue")
        };
        AnsiConsole.Write(rule);
        AnsiConsole.WriteLine();
        
        if (copilotStatus != null)
        {
            ShowCopilotStatus(copilotStatus);
        }
    }
    
    /// <summary>
    /// Shows Copilot CLI status.
    /// </summary>
    public static void ShowCopilotStatus(CliChecker.CopilotStatus status)
    {
        var table = new Table()
            .Border(TableBorder.Rounded)
            .AddColumn("Check")
            .AddColumn("Status");
        
        table.AddRow(
            "Copilot CLI Installed",
            status.IsInstalled ? "[green]✓ Installed[/]" : "[red]✗ Not Installed[/]");
        
        table.AddRow(
            "GH_TOKEN Environment Variable",
            status.IsTokenSet ? "[green]✓ Set[/]" : "[grey]○ Not Set[/]");
        
        table.AddRow(
            "Authentication Status",
            status.IsAuthenticated ? "[green]✓ Authenticated[/]" : "[red]✗ Not Authenticated[/]");
        
        AnsiConsole.Write(table);
        AnsiConsole.WriteLine();
        
        if (status.IsInstalled && (status.IsTokenSet || status.IsAuthenticated))
        {
            ShowSuccess("Copilot CLI is ready to use!");
            AnsiConsole.WriteLine();
            return;
        }
        
        if (!string.IsNullOrEmpty(status.ErrorMessage))
        {
            ShowError(status.ErrorMessage);
            AnsiConsole.WriteLine();
        }
        
        if (!status.IsInstalled)
        {
            AnsiConsole.MarkupLine("[yellow]To install Copilot CLI:[/]");
            AnsiConsole.MarkupLine("  [cyan]winget install GitHub.Copilot[/]");
            AnsiConsole.WriteLine();
        }
        
        if (status.IsInstalled && !status.IsAuthenticated && !status.IsTokenSet)
        {
            AnsiConsole.MarkupLine("[yellow]To authenticate:[/]");
            AnsiConsole.MarkupLine("  [cyan]copilot[/] then type [cyan]/login[/]");
            AnsiConsole.MarkupLine("  [dim]or set GH_TOKEN environment variable[/]");
            AnsiConsole.WriteLine();
        }
    }
    
    /// <summary>
    /// Shows a success message.
    /// </summary>
    public static void ShowSuccess(string message)
    {
        AnsiConsole.MarkupLine($"[green]✓[/] {Markup.Escape(message)}");
    }
    
    /// <summary>
    /// Shows an error message.
    /// </summary>
    public static void ShowError(string message)
    {
        AnsiConsole.MarkupLine($"[red]✗[/] {Markup.Escape(message)}");
    }
    
    /// <summary>
    /// Shows a warning message.
    /// </summary>
    public static void ShowWarning(string message)
    {
        AnsiConsole.MarkupLine($"[yellow]![/] {Markup.Escape(message)}");
    }
    
    /// <summary>
    /// Shows an info message.
    /// </summary>
    public static void ShowInfo(string message)
    {
        AnsiConsole.MarkupLine($"[blue]ℹ[/] {Markup.Escape(message)}");
    }
    
    /// <summary>
    /// Shows a panel with content.
    /// </summary>
    public static void ShowPanel(string title, string content, Color borderColor = default)
    {
        var color = borderColor == default ? Color.Blue : borderColor;
        
        var panel = new Panel(Markup.Escape(content))
        {
            Header = new PanelHeader($"[bold] {Markup.Escape(title)} [/]"),
            Border = BoxBorder.Rounded,
            BorderStyle = new Style(color),
            Padding = new Padding(2, 1),
            Expand = true
        };
        
        AnsiConsole.Write(panel);
        AnsiConsole.WriteLine();
    }
    
    /// <summary>
    /// Shows a tweet comparison (original vs improved).
    /// </summary>
    public static void ShowTweetComparison(string original, string improved)
    {
        var grid = new Grid()
            .AddColumn()
            .AddColumn();
        
        var originalPanel = new Panel(Markup.Escape(original))
        {
            Header = new PanelHeader("[bold grey] Original [/]"),
            Border = BoxBorder.Rounded,
            BorderStyle = new Style(Color.Grey),
            Padding = new Padding(1, 0)
        };
        
        var improvedPanel = new Panel(Markup.Escape(improved))
        {
            Header = new PanelHeader("[bold green] Improved [/]"),
            Border = BoxBorder.Rounded,
            BorderStyle = new Style(Color.Green),
            Padding = new Padding(1, 0)
        };
        
        grid.AddRow(originalPanel, improvedPanel);
        AnsiConsole.Write(grid);
        
        // Show character counts
        AnsiConsole.MarkupLine($"[grey]Characters: {original.Length} → {improved.Length}[/]");
        AnsiConsole.WriteLine();
    }
    
    /// <summary>
    /// Prompts user to select from a list of options.
    /// </summary>
    public static T SelectFromList<T>(string title, IEnumerable<T> choices, Func<T, string>? displaySelector = null) where T : notnull
    {
        var prompt = new SelectionPrompt<T>()
            .Title(title)
            .PageSize(10)
            .MoreChoicesText("[grey](Move up/down to see more)[/]")
            .HighlightStyle(Style.Parse("blue"))
            .AddChoices(choices);
        
        if (displaySelector != null)
        {
            prompt.UseConverter(displaySelector);
        }
        
        return AnsiConsole.Prompt(prompt);
    }
    
    /// <summary>
    /// Prompts for text input.
    /// </summary>
    public static string AskText(string prompt, string? defaultValue = null)
    {
        var textPrompt = new TextPrompt<string>(prompt);
        
        if (defaultValue != null)
        {
            textPrompt.DefaultValue(defaultValue);
        }
        
        return AnsiConsole.Prompt(textPrompt);
    }
    
    /// <summary>
    /// Prompts for multiline text input (tweet/post).
    /// </summary>
    public static string AskTweet()
    {
        AnsiConsole.MarkupLine("[yellow]Enter your tweet/post[/] [grey](press Enter twice to finish):[/]");
        
        var lines = new List<string>();
        var emptyCount = 0;
        
        while (emptyCount < 1)
        {
            var line = System.Console.ReadLine() ?? string.Empty;
            if (string.IsNullOrEmpty(line))
            {
                emptyCount++;
            }
            else
            {
                emptyCount = 0;
                lines.Add(line);
            }
        }
        
        return string.Join("\n", lines).Trim();
    }
    
    /// <summary>
    /// Prompts for TweetStyle selection.
    /// </summary>
    public static TweetStyle SelectStyle(TweetStyle current)
    {
        return SelectFromList(
            $"[yellow]Select style[/] [grey](current: {current})[/]",
            Enum.GetValues<TweetStyle>(),
            style => style switch
            {
                TweetStyle.Professional => "💼 Professional - Polished and authoritative",
                TweetStyle.Friendly => "😊 Friendly - Warm and conversational",
                TweetStyle.Hype => "🔥 Hype - Exciting and energetic",
                _ => style.ToString()
            });
    }
    
    /// <summary>
    /// Prompts for EmojiLevel selection.
    /// </summary>
    public static EmojiLevel SelectEmojiLevel(EmojiLevel current)
    {
        return SelectFromList(
            $"[yellow]Select emoji level[/] [grey](current: {current})[/]",
            Enum.GetValues<EmojiLevel>(),
            level => level switch
            {
                EmojiLevel.Low => "😐 Low - Minimal emojis (0-1)",
                EmojiLevel.Default => "🙂 Default - Balanced (1-3)",
                EmojiLevel.High => "🤩 High - Generous emojis (3-5)",
                _ => level.ToString()
            });
    }
    
    /// <summary>
    /// Shows history of improvements.
    /// </summary>
    public static void ShowHistory(List<(string Original, string Improved, TweetStyle Style)> history)
    {
        if (history.Count == 0)
        {
            ShowInfo("No improvements yet this session.");
            return;
        }
        
        var table = new Table()
            .RoundedBorder()
            .BorderColor(Color.Blue)
            .Title("[bold]Session History[/]")
            .AddColumn("#", col => col.Centered())
            .AddColumn("Style")
            .AddColumn("Original")
            .AddColumn("Improved");
        
        for (int i = 0; i < history.Count; i++)
        {
            var (original, improved, style) = history[i];
            var truncOriginal = original.Length > 40 ? original[..37] + "..." : original;
            var truncImproved = improved.Length > 40 ? improved[..37] + "..." : improved;
            
            table.AddRow(
                $"[blue]{i + 1}[/]",
                style.ToString(),
                Markup.Escape(truncOriginal),
                Markup.Escape(truncImproved));
        }
        
        AnsiConsole.Write(table);
        AnsiConsole.WriteLine();
    }
    
    /// <summary>
    /// Waits for user to press any key.
    /// </summary>
    public static void WaitForKey(string message = "Press any key to continue...")
    {
        AnsiConsole.MarkupLine($"[grey]{Markup.Escape(message)}[/]");
        System.Console.ReadKey(true);
    }
}
