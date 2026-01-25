using PostHelper.Cli.Models;
using PostHelper.Cli.Services;
using PostHelper.Cli.UI;
using Refractored.GitHub.Copilot.SDK.Helpers;
using Spectre.Console;
using System.CommandLine;

// ════════════════════════════════════════════════════════════════════════════
// PostHelper CLI - Improve your tweets with AI
// ════════════════════════════════════════════════════════════════════════════

// Check if running in interactive mode (no args and not piped input)
// Use Environment.UserInteractive and check for actual piped content
var hasArgs = args.Length > 0;
var hasPipedInput = Console.IsInputRedirected && Console.In.Peek() != -1;
var isInteractive = !hasArgs && !hasPipedInput;

if (isInteractive)
{
    // Interactive mode - run full UI workflow
    var copilotStatus = await CliChecker.CheckCopilotStatusSilentAsync();
    var workflow = new AppWorkflow();
    await workflow.RunAsync(copilotStatus);
    return 0;
}

// CLI mode - parse arguments and run single operation
var tweetArgument = new Argument<string?>("tweet")
{
    Description = "The tweet text to improve (or pipe via stdin)",
    Arity = ArgumentArity.ZeroOrOne
};

var styleOption = new Option<TweetStyle>("--style", "-s")
{
    Description = "The style/tone for the improved tweet",
    DefaultValueFactory = _ => TweetStyle.Professional
};

var emojiOption = new Option<EmojiLevel>("--emoji", "-e")
{
    Description = "The level of emoji usage",
    DefaultValueFactory = _ => EmojiLevel.Default
};

var modelOption = new Option<string?>("--model", "-m")
{
    Description = "The AI model to use (interactive picker if not specified)"
};

var rootCommand = new RootCommand("Improve your tweets with AI powered by GitHub Copilot")
{
    tweetArgument,
    styleOption,
    emojiOption,
    modelOption
};

rootCommand.SetAction(async (parseResult, ct) =>
{
    var tweet = parseResult.GetValue(tweetArgument);
    var style = parseResult.GetValue(styleOption);
    var emoji = parseResult.GetValue(emojiOption);
    var model = parseResult.GetValue(modelOption);
    await RunCliAsync(tweet, style, emoji, model);
});

return await rootCommand.Parse(args).InvokeAsync();

async Task RunCliAsync(string? tweet, TweetStyle style, EmojiLevel emoji, string? model)
{
    // Get tweet from stdin if not provided as argument
    if (string.IsNullOrWhiteSpace(tweet))
    {
        if (Console.IsInputRedirected)
        {
            tweet = await Console.In.ReadToEndAsync();
        }
        else
        {
            tweet = AnsiConsole.Prompt(
                new TextPrompt<string>("[yellow]Enter your tweet:[/]")
                    .PromptStyle("green"));
        }
    }

    tweet = tweet?.Trim();
    if (string.IsNullOrWhiteSpace(tweet))
    {
        AnsiConsole.MarkupLine("[red]No tweet provided.[/]");
        return;
    }

    // Check Copilot status
    var status = await CliChecker.CheckCopilotStatusSilentAsync();
    if (!CliChecker.IsReady(status))
    {
        AnsiConsole.MarkupLine($"[red]{status.ErrorMessage}[/]");
        return;
    }

    // Select model
    if (string.IsNullOrWhiteSpace(model))
    {
        model = await ModelSelector.SelectModelAsync();
        if (model == null)
            return;
    }

    // Improve tweet
    await using var improver = new TweetImprover();
    
    var initialized = await AnsiConsole.Status()
        .StartAsync("Initializing Copilot...", async ctx =>
        {
            return await improver.InitializeAsync(model);
        });

    if (!initialized)
        return;

    var improved = await AnsiConsole.Status()
        .StartAsync("Improving tweet...", async ctx =>
        {
            return await improver.ImproveAsync(tweet, style, emoji);
        });

    if (improved == null)
    {
        AnsiConsole.MarkupLine("[red]Failed to improve tweet.[/]");
        return;
    }

    // Output only the improved tweet (for piping)
    Console.WriteLine(improved);
}
