using Spectre.Console;
using PostHelper.Cli.Models;
using PostHelper.Cli.Services;
using Refractored.GitHub.Copilot.SDK.Helpers;

namespace PostHelper.Cli.UI;

/// <summary>
/// Main application workflow using Spectre.Console.
/// </summary>
public class AppWorkflow
{
    private string? _currentTweet;
    private string? _improvedTweet;
    private TweetStyle _style = TweetStyle.Professional;
    private EmojiLevel _emojiLevel = EmojiLevel.Default;
    private string? _selectedModel;
    private HistoryData _history = new();
    private UserSettings _settings = new();
    private Platform _platform = Platform.Twitter;
    private int _maxLength = 280;
    
    /// <summary>
    /// Runs the interactive application workflow.
    /// </summary>
    public async Task RunAsync(CliChecker.CopilotStatus copilotStatus)
    {
        ConsoleUI.ShowHeader(copilotStatus);
        
        if (!CliChecker.IsReady(copilotStatus))
        {
            ConsoleUI.WaitForKey("Press any key to exit...");
            return;
        }
        
        // Load settings and history
        _settings = await SettingsService.LoadAsync();
        _style = _settings.Style;
        _emojiLevel = _settings.EmojiLevel;
        _platform = _settings.Platform;
        _maxLength = PlatformService.GetMaxLength(_platform, _settings.CustomMaxLength);
        _history = await HistoryService.LoadAsync();
        
        // Select model (prefer saved, then auto-select)
        await SelectDefaultModelAsync();
        
        await MainMenuLoopAsync();
    }
    
    private async Task SelectDefaultModelAsync()
    {
        var models = await AnsiConsole.Status()
            .Spinner(Spinner.Known.Dots)
            .SpinnerStyle(Style.Parse("blue"))
            .StartAsync("[blue]Loading available models...[/]", async ctx =>
            {
                return await ModelSelector.GetModelsFromCliAsync();
            });
        
        if (models == null || models.Length == 0)
        {
            ConsoleUI.ShowWarning("Could not fetch models. You'll need to select one manually.");
            return;
        }
        
        // Use saved model if available and still valid
        if (!string.IsNullOrEmpty(_settings.PreferredModel) && 
            models.Contains(_settings.PreferredModel, StringComparer.OrdinalIgnoreCase))
        {
            _selectedModel = _settings.PreferredModel;
            ConsoleUI.ShowSuccess($"Using saved model: {_selectedModel}");
            return;
        }
        
        // Prefer 0x multiplier models: gpt-5-mini first, then gpt-4.1
        var preferredModels = new[] { "gpt-5-mini", "gpt-4.1" };
        
        foreach (var preferred in preferredModels)
        {
            var match = models.FirstOrDefault(m => m.Equals(preferred, StringComparison.OrdinalIgnoreCase));
            if (match != null)
            {
                _selectedModel = match;
                ConsoleUI.ShowSuccess($"Using model: {_selectedModel}");
                return;
            }
        }
        
        // Fallback to first available
        _selectedModel = models[0];
        ConsoleUI.ShowSuccess($"Using model: {_selectedModel}");
    }
    
    private async Task MainMenuLoopAsync()
    {
        while (true)
        {
            var choices = new List<string>();
            
            // Input options
            if (string.IsNullOrEmpty(_currentTweet))
            {
                choices.Add("✍️ Enter Tweet");
                choices.Add("🔗 Draft from URL");
            }
            else
            {
                choices.Add("✍️ Enter New Tweet");
                choices.Add("🔗 Draft from URL");
                choices.Add("🚀 Improve Tweet");
            }
            
            // Settings
            choices.Add($"🎨 Style: {_style}");
            choices.Add($"😀 Emoji: {_emojiLevel}");
            choices.Add($"📱 Platform: {_platform.GetDisplayName()} ({_maxLength} chars)");
            choices.Add($"🤖 Model: {_selectedModel ?? "(auto-select)"}");
            
            // Post-improvement options
            if (!string.IsNullOrEmpty(_improvedTweet))
            {
                choices.Add("👁️ View Last Result");
                choices.Add("📋 Copy to Clipboard");
                choices.Add("🔄 Try Again");
            }
            
            if (_history.Items.Count > 0)
            {
                choices.Add("📜 View History");
            }
            
            choices.Add("❌ Exit");
            
            AnsiConsole.WriteLine();
            var action = ConsoleUI.SelectFromList("[bold]Main Menu[/]", choices);
            
            // Parse action (remove emoji prefix for matching)
            if (action.StartsWith("✍️"))
            {
                await EnterTweetAsync();
            }
            else if (action.StartsWith("🔗"))
            {
                await DraftFromUrlAsync();
            }
            else if (action.StartsWith("🚀"))
            {
                await ImproveTweetAsync();
            }
            else if (action.StartsWith("🎨"))
            {
                _style = ConsoleUI.SelectStyle(_style);
                _settings.Style = _style;
                await SettingsService.SaveAsync(_settings);
                ConsoleUI.ShowSuccess($"Style set to {_style}");
            }
            else if (action.StartsWith("😀"))
            {
                _emojiLevel = ConsoleUI.SelectEmojiLevel(_emojiLevel);
                _settings.EmojiLevel = _emojiLevel;
                await SettingsService.SaveAsync(_settings);
                ConsoleUI.ShowSuccess($"Emoji level set to {_emojiLevel}");
            }
            else if (action.StartsWith("📱"))
            {
                await SelectPlatformAsync();
            }
            else if (action.StartsWith("🤖"))
            {
                await SelectModelAsync();
            }
            else if (action.StartsWith("👁️"))
            {
                ShowLastResult();
            }
            else if (action.StartsWith("📋"))
            {
                await CopyToClipboardAsync();
            }
            else if (action.StartsWith("🔄"))
            {
                await ImproveTweetAsync();
            }
            else if (action.StartsWith("📜"))
            {
                await ShowHistory();
            }
            else if (action.StartsWith("❌"))
            {
                if (AnsiConsole.Confirm("Are you sure you want to exit?"))
                {
                    return;
                }
            }
        }
    }
    
    private async Task EnterTweetAsync()
    {
        _currentTweet = ConsoleUI.AskTweet();
        
        if (string.IsNullOrWhiteSpace(_currentTweet))
        {
            ConsoleUI.ShowWarning("No tweet entered.");
            _currentTweet = null;
            return;
        }
        
        ConsoleUI.ShowSuccess($"Tweet entered ({_currentTweet.Length}/{_maxLength} characters)");
        ConsoleUI.ShowPanel("Your Tweet", _currentTweet, Color.Grey);
        
        // Show warning if exceeds max length
        var warning = PlatformService.GetLengthWarning(_currentTweet, _maxLength);
        if (warning != null)
        {
            ConsoleUI.ShowWarning(warning);
        }
        
        // Clear previous improvement
        _improvedTweet = null;
        
        // Ask if user wants to improve now
        if (AnsiConsole.Confirm("Improve this tweet now?", defaultValue: true))
        {
            await ImproveTweetAsync();
        }
    }
    
    private async Task DraftFromUrlAsync()
    {
        AnsiConsole.WriteLine();
        var url = AnsiConsole.Prompt(
            new TextPrompt<string>("[yellow]Enter URL:[/]")
                .PromptStyle("green"));
        
        if (string.IsNullOrWhiteSpace(url))
        {
            ConsoleUI.ShowWarning("No URL provided.");
            return;
        }
        
        // Fetch content from URL
        var content = await AnsiConsole.Status()
            .Spinner(Spinner.Known.Star)
            .SpinnerStyle(Style.Parse("blue bold"))
            .StartAsync("[blue]Fetching content from URL...[/]", async ctx =>
            {
                return await ContentFetcher.FetchAndExtractAsync(url);
            });
        
        if (content == null)
            return;
        
        ConsoleUI.ShowSuccess("Content fetched successfully!");
        
        // Show preview of content
        AnsiConsole.WriteLine();
        var previewLength = Math.Min(200, content.Length);
        var preview = content[..previewLength];
        if (content.Length > previewLength)
            preview += "...";
        
        ConsoleUI.ShowPanel("Content Preview", preview, Color.Grey);
        
        // Ask if user wants to include URL in tweet
        AnsiConsole.WriteLine();
        var includeUrl = AnsiConsole.Confirm("Include URL in the drafted tweet?", defaultValue: true);
        
        // Select model if not already selected
        var model = _selectedModel;
        if (string.IsNullOrEmpty(model))
        {
            model = await ModelSelector.SelectModelAsync();
            if (model == null)
            {
                return;
            }
        }
        
        // Draft tweet from content
        await using var summarizer = new ContentSummarizer();
        
        var initialized = await AnsiConsole.Status()
            .Spinner(Spinner.Known.Star)
            .SpinnerStyle(Style.Parse("blue bold"))
            .StartAsync("[blue]🔌 Connecting to Copilot...[/]", async ctx =>
            {
                return await summarizer.InitializeAsync(model);
            });
        
        if (!initialized)
        {
            return;
        }
        
        _improvedTweet = await AnsiConsole.Status()
            .Spinner(Spinner.Known.Star)
            .SpinnerStyle(Style.Parse("green bold"))
            .StartAsync($"[yellow]🤖 Copilot is drafting a tweet...[/]", async ctx =>
            {
                return await summarizer.SummarizeAndDraftAsync(content, _style, _emojiLevel, _maxLength, url, includeUrl);
            });
        
        if (_improvedTweet == null)
        {
            ConsoleUI.ShowError("Failed to draft tweet from content.");
            return;
        }
        
        // Add to history and save
        var historyItem = new HistoryItem(
            $"URL: {url}",
            _improvedTweet,
            _style,
            _emojiLevel,
            model,
            DateTime.UtcNow,
            _maxLength,
            _platform);
        _history.Items.Add(historyItem);
        await HistoryService.AddAsync(historyItem);
        
        // Show result
        AnsiConsole.WriteLine();
        ConsoleUI.ShowSuccess("Tweet drafted from content!");
        ConsoleUI.ShowPanel("Drafted Tweet", _improvedTweet, Color.Green);
        
        // Ask if user wants to improve it further
        if (AnsiConsole.Confirm("Improve this draft further?", defaultValue: false))
        {
            _currentTweet = _improvedTweet;
            _improvedTweet = null;
            await ImproveTweetAsync();
        }
        else
        {
            _currentTweet = null;
        }
    }
    private async Task SelectPlatformAsync()
    {
        _platform = ConsoleUI.SelectPlatform(_platform);
        
        if (_platform == Platform.Custom)
        {
            _maxLength = ConsoleUI.AskCustomMaxLength(_settings.CustomMaxLength);
            _settings.CustomMaxLength = _maxLength;
        }
        else
        {
            _maxLength = _platform.GetDefaultLimit();
            _settings.CustomMaxLength = _maxLength;
        }
        
        _settings.Platform = _platform;
        await SettingsService.SaveAsync(_settings);
        ConsoleUI.ShowSuccess($"Platform set to {_platform.GetDisplayName()} ({_maxLength} characters)");
    }
    
    private async Task SelectModelAsync()
    {
        var models = await AnsiConsole.Status()
            .Spinner(Spinner.Known.Dots)
            .SpinnerStyle(Style.Parse("blue"))
            .StartAsync("Fetching available models...", async ctx =>
            {
                return await ModelSelector.GetModelsFromCliAsync();
            });
        
        if (models == null || models.Length == 0)
        {
            ConsoleUI.ShowError("Could not fetch models from Copilot CLI.");
            return;
        }
        
        var choices = models.ToList();
        choices.Insert(0, "(auto-select on improve)");
        
        var selected = ConsoleUI.SelectFromList("[yellow]Select a model[/]", choices);
        
        if (selected == "(auto-select on improve)")
        {
            _selectedModel = null;
            _settings.PreferredModel = null;
            await SettingsService.SaveAsync(_settings);
            ConsoleUI.ShowSuccess("Model will be selected when improving.");
        }
        else
        {
            _selectedModel = selected;
            _settings.PreferredModel = selected;
            await SettingsService.SaveAsync(_settings);
            ConsoleUI.ShowSuccess($"Model set to {_selectedModel}");
        }
    }
    
    private async Task ImproveTweetAsync()
    {
        if (string.IsNullOrEmpty(_currentTweet))
        {
            ConsoleUI.ShowWarning("Please enter a tweet first.");
            return;
        }
        
        // Select model if not already selected
        var model = _selectedModel;
        if (string.IsNullOrEmpty(model))
        {
            model = await ModelSelector.SelectModelAsync();
            if (model == null)
            {
                return;
            }
        }
        
        await using var improver = new TweetImprover();
        
        var initialized = await AnsiConsole.Status()
            .Spinner(Spinner.Known.Star)
            .SpinnerStyle(Style.Parse("blue bold"))
            .StartAsync("[blue]🔌 Connecting to Copilot...[/]", async ctx =>
            {
                return await improver.InitializeAsync(model);
            });
        
        if (!initialized)
        {
            return;
        }
        
        _improvedTweet = await AnsiConsole.Status()
            .Spinner(Spinner.Known.Star)
            .SpinnerStyle(Style.Parse("green bold"))
            .StartAsync($"[yellow]🤖 Copilot is improving your tweet...[/]", async ctx =>
            {
                return await improver.ImproveAsync(_currentTweet, _style, _emojiLevel, _maxLength);
            });
        
        if (_improvedTweet == null)
        {
            ConsoleUI.ShowError("Failed to improve tweet.");
            return;
        }
        
        // Add to history and save
        var historyItem = new HistoryItem(
            _currentTweet,
            _improvedTweet,
            _style,
            _emojiLevel,
            model,
            DateTime.UtcNow,
            _maxLength,
            _platform);
        _history.Items.Add(historyItem);
        await HistoryService.AddAsync(historyItem);
        
        // Show comparison
        AnsiConsole.WriteLine();
        ConsoleUI.ShowSuccess("Tweet improved!");
        ConsoleUI.ShowTweetComparison(_currentTweet, _improvedTweet);
    }
    
    private void ShowLastResult()
    {
        if (string.IsNullOrEmpty(_currentTweet) || string.IsNullOrEmpty(_improvedTweet))
        {
            ConsoleUI.ShowWarning("No improvement to show.");
            return;
        }
        
        ConsoleUI.ShowTweetComparison(_currentTweet, _improvedTweet);
    }
    
    private async Task CopyToClipboardAsync()
    {
        if (string.IsNullOrEmpty(_improvedTweet))
        {
            ConsoleUI.ShowWarning("No improved tweet to copy.");
            return;
        }
        
        try
        {
            await TextCopy.ClipboardService.SetTextAsync(_improvedTweet);
            ConsoleUI.ShowSuccess("Copied to clipboard!");
        }
        catch
        {
            // Fallback: just show the text
            ConsoleUI.ShowWarning("Could not copy to clipboard. Here's the tweet:");
            AnsiConsole.WriteLine(_improvedTweet);
        }
    }
    
    private async Task ShowHistory()
    {
        if (_history.Items.Count == 0)
        {
            ConsoleUI.ShowInfo("No history yet.");
            ConsoleUI.WaitForKey();
            return;
        }
        
        var table = new Table()
            .RoundedBorder()
            .BorderColor(Color.Blue)
            .Title("[bold]Tweet History[/]")
            .AddColumn("#", col => col.Centered())
            .AddColumn("Date")
            .AddColumn("Platform")
            .AddColumn("Style")
            .AddColumn("Original")
            .AddColumn("Improved");
        
        var items = _history.Items.OrderByDescending(x => x.Timestamp).Take(20).ToList();
        
        for (int i = 0; i < items.Count; i++)
        {
            var item = items[i];
            var truncOriginal = item.Original.Length > 30 ? item.Original[..27] + "..." : item.Original;
            var truncImproved = item.Improved.Length > 30 ? item.Improved[..27] + "..." : item.Improved;
            
            table.AddRow(
                $"[blue]{i + 1}[/]",
                item.Timestamp.ToLocalTime().ToString("MM/dd HH:mm"),
                $"{item.Platform} ({item.MaxLength})",
                item.Style.ToString(),
                Markup.Escape(truncOriginal.ReplaceLineEndings(" ")),
                Markup.Escape(truncImproved.ReplaceLineEndings(" ")));
        }
        
        AnsiConsole.Write(table);
        AnsiConsole.MarkupLine($"[grey]History file: {Markup.Escape(HistoryService.GetHistoryFilePath())}[/]");
        AnsiConsole.WriteLine();
        
        // Option to view full item
        if (AnsiConsole.Confirm("View a specific item in full?", defaultValue: false))
        {
            var choice = AnsiConsole.Prompt(
                new TextPrompt<int>("Enter item number:")
                    .Validate(n => n >= 1 && n <= items.Count 
                        ? ValidationResult.Success() 
                        : ValidationResult.Error($"Enter 1-{items.Count}")));
            
            var selected = items[choice - 1];
            await ShowHistoryItemActions(selected);
        }
    }
    
    private async Task ShowHistoryItemActions(HistoryItem item)
    {
        while (true)
        {
            ConsoleUI.ShowTweetComparison(item.Original, item.Improved, item.MaxLength);
            
            AnsiConsole.WriteLine();
            AnsiConsole.MarkupLine($"[grey]Original used: Platform={item.Platform.GetDisplayName()}, MaxLength={item.MaxLength}, Style={item.Style}, Emoji={item.EmojiLevel}, Model={item.Model}[/]");
            AnsiConsole.MarkupLine($"[yellow]Current settings: Platform={_platform.GetDisplayName()}, MaxLength={_maxLength}, Style={_style}, Emoji={_emojiLevel}[/]");
            AnsiConsole.WriteLine();
            
            var choices = new List<string>
            {
                "📋 Copy to Clipboard",
                "🔄 Re-analyze with Current Settings",
                $"🎨 Change Style (Current: {_style})",
                $"😀 Change Emoji Level (Current: {_emojiLevel})",
                "⬅️ Back to History"
            };
            
            var action = ConsoleUI.SelectFromList("[bold]What would you like to do?[/]", choices);
            
            if (action.StartsWith("📋"))
            {
                await CopyHistoryItemToClipboardAsync(item.Improved);
            }
            else if (action.StartsWith("🔄"))
            {
                var reanalyzed = await ReanalyzeHistoryItemAsync(item.Original);
                if (reanalyzed)
                {
                    // After re-analyzing successfully, exit to main menu
                    return;
                }
            }
            else if (action.StartsWith("🎨"))
            {
                _style = ConsoleUI.SelectStyle(_style);
                _settings.Style = _style;
                await SettingsService.SaveAsync(_settings);
                ConsoleUI.ShowSuccess($"Style set to {_style}");
                ConsoleUI.WaitForKey();
            }
            else if (action.StartsWith("😀"))
            {
                _emojiLevel = ConsoleUI.SelectEmojiLevel(_emojiLevel);
                _settings.EmojiLevel = _emojiLevel;
                await SettingsService.SaveAsync(_settings);
                ConsoleUI.ShowSuccess($"Emoji level set to {_emojiLevel}");
                ConsoleUI.WaitForKey();
            }
            else if (action.StartsWith("⬅️"))
            {
                return;
            }
        }
    }
    
    private async Task CopyHistoryItemToClipboardAsync(string text)
    {
        try
        {
            await TextCopy.ClipboardService.SetTextAsync(text);
            ConsoleUI.ShowSuccess("Copied to clipboard!");
        }
        catch
        {
            // Fallback: just show the text
            ConsoleUI.ShowWarning("Could not copy to clipboard. Here's the tweet:");
            AnsiConsole.WriteLine(text);
        }
        ConsoleUI.WaitForKey();
    }
    
    private async Task<bool> ReanalyzeHistoryItemAsync(string originalText)
    {
        // Set the current tweet to the original text from history
        _currentTweet = originalText;
        
        AnsiConsole.WriteLine();
        ConsoleUI.ShowSuccess($"Re-analyzing with current settings (Style: {_style}, Emoji: {_emojiLevel})...");
        AnsiConsole.WriteLine();
        
        // Improve the tweet with current settings
        await ImproveTweetAsync();
        
        // The improved tweet is now in _improvedTweet and has been saved to history
        if (!string.IsNullOrEmpty(_improvedTweet))
        {
            AnsiConsole.WriteLine();
            ConsoleUI.ShowSuccess("✓ Re-analysis complete! New entry saved to history.");
            ConsoleUI.WaitForKey("Press any key to return to main menu...");
            return true;
        }
        
        return false;
    }
}
