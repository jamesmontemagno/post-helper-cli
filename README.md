# 📝 PostHelper CLI

> [!IMPORTANT]
> **PostHelper CLI is retired and is no longer actively developed.** Existing versions, this repository, and downloads remain available. See [Moving to Copilot](#moving-to-copilot) for a manual alternative.

Improve your tweets and social media posts with AI powered by the GitHub Copilot SDK.

## Moving to Copilot

You can use a supported Copilot client, such as [GitHub Copilot CLI](https://docs.github.com/en/copilot/how-tos/copilot-cli/use-copilot-cli/overview), to draft a post manually:

1. Open and authenticate with your Copilot client.
2. Paste a draft, or copy the relevant text from an article into the following prompt. Include the URL if you want it in the post; don't assume the client can access the page.

   ```text
   Turn the following draft or article text into a social media post.
   Platform: [platform and character limit]
   Tone: [professional, friendly, or hype]
   Emoji level: [low, default, or high]
   Include this URL if provided: [URL or none]
   Return only the draft; do not publish it.

   Text: [paste draft or article text here]
   ```

3. Review the result, check facts and length, and copy it wherever you want to use it.

Share only content you're comfortable sending to the client. This is a manual alternative, not a drop-in replacement for PostHelper commands, scripts, history, or settings; it does not publish posts.

### Optional: preserve data and uninstall

Before uninstalling, copy `history.json` and `settings.json`, if present, from the `PostHelper` folder under .NET's `LocalApplicationData` directory to a safe location. The base directory depends on your operating system and environment (on Windows, it is typically `%LOCALAPPDATA%`). If you have history, the CLI's history view displays the history file path; settings are in the same folder. These files are not automatically imported into Copilot.

If you installed the global .NET tool and no longer need it, uninstall the **package** `PostHelper` (the command name was `post-helper`):

```bash
dotnet tool uninstall -g PostHelper
```

Keep your backup for reference; uninstalling the tool is optional.

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet)
![License](https://img.shields.io/badge/license-MIT-green)
![GitHub Copilot](https://img.shields.io/badge/GitHub%20Copilot-SDK-000?logo=github)

<img width="766" height="376" alt="Screenshot 2026-02-13 at 11 32 41 AM" src="https://github.com/user-attachments/assets/20721027-838d-4db4-8ae6-3da3fd6cc3fe" />

<img width="773" height="467" alt="Screenshot 2026-02-13 at 11 32 28 AM" src="https://github.com/user-attachments/assets/8d693f04-5803-4932-b4fe-01e749a0468c" />

## ✨ Features

- **🎨 Interactive UI** - Beautiful ASCII art header, status display, and menu-driven workflow
- **🎯 Multiple Styles** - Professional, Friendly, or Hype modes
- **😊 Emoji Control** - Low, Default, or High emoji levels
- **📱 Multi-Platform Support** - Smart character limits for Twitter (280), Bluesky (300), Mastodon (500), Threads (500), LinkedIn (3000), Facebook (63206), or Custom
- **🤖 Smart Model Selection** - Auto-selects efficient models (gpt-5-mini, gpt-4.1)
- **📋 Clipboard Support** - Copy improved tweets directly to clipboard
- **📜 Session History** - View all improvements with platform and length info
- **📥 Dual Mode** - Interactive UI or CLI for scripting/piping
- **⚙️ Settings Persistence** - Remember your preferred platform and custom lengths
- **🔗 URL-to-Tweet** - Draft tweets from blog posts and articles with content preview and optional URL inclusion

## 📋 Prerequisites

The setup and usage instructions below are retained for existing versions of the retired CLI.

- [.NET 10.0 SDK](https://dotnet.microsoft.com/download) or later
- [GitHub Copilot CLI](https://docs.github.com/en/copilot) installed and authenticated

### Installing GitHub Copilot CLI

```bash
# Windows (WinGet)
winget install GitHub.Copilot

# macOS/Linux (Homebrew)
brew install copilot-cli

# All platforms (npm)
npm install -g @github/copilot
```

Then authenticate:
```bash
copilot
# Type /login and follow the prompts
```

## 🚀 Installation

### As a .NET Tool (Recommended)

```bash
dotnet tool install -g PostHelper
```

### From Source

```bash
git clone https://github.com/jamesmontemagno/post-helper-cli.git
cd post-helper-cli
dotnet build
```

## 📖 Usage

## 🧰 `dnx` in .NET 10 (run without installing)

.NET 10 includes **`dotnet dnx`** (and on Windows a `dnx` shim) to **execute a .NET tool package from NuGet without permanently installing it**—think of it like `npx`, but for .NET tools.

For PostHelper, this means you can do:

```bash
dnx PostHelper
```

That will restore/run the `PostHelper` tool package and launch the interactive UI.

### Passing arguments to the tool

`dnx` has its own options (like `--version`, `--source`, etc.). To pass arguments through to the tool itself, use `--`:

```bash
# Show PostHelper help (forwarded)
dnx PostHelper -- -h

# Improve a tweet in one shot
dnx PostHelper -- "Check out my new blog post!" --style Friendly --emoji Default
```

### Pinning a version

You can specify a version using `@`:

```bash
dnx PostHelper@1.2.3
```

If you’d rather install it permanently, use the .NET tool install approach below.

### Interactive Mode (Recommended)

Simply run without arguments for the full interactive experience:

```bash
post-helper
```

This launches the interactive UI with:
- ASCII art header and Copilot status check
- Auto-selected efficient model (gpt-5-mini or gpt-4.1)
- Menu to enter tweets, change style/emoji, view history
- Side-by-side comparison of original vs improved
- One-click copy to clipboard

### CLI Mode

For scripting and piping, use arguments:

```bash
# With tweet as argument
post-helper "Check out my new blog post!"

# Pipe from stdin
echo "Check out my new blog post!" | post-helper
```

### URL-to-Tweet Mode

Draft tweets directly from blog posts and articles:

#### Interactive Mode

Simply run `post-helper` and select "🔗 Draft from URL":
- Enter the URL of your blog post or article
- System fetches and shows a content preview
- Confirm if you want the URL included in the tweet
- AI drafts a tweet from the content
- Option to improve the draft further with your current style/emoji settings

#### CLI Mode

```bash
# Draft a tweet from a URL
post-helper --url "https://example.com/blog-post"

# With style and emoji options
post-helper --url "https://myblog.com/article" --style Friendly --emoji High

# Specify model
post-helper --url "https://example.com/post" --model gpt-4o

# Pipe to clipboard
post-helper --url "https://example.com/blog" | pbcopy
```

The AI will:
1. Fetch and extract the article content
2. Show you a preview of what was extracted
3. Ask if you want the URL included in the tweet
4. Draft a compelling tweet that captures the key points
5. Automatically save to history for later reference

### Style Options

```bash
# Professional style (default)
post-helper "Check out my new blog post!" --style Professional

# Friendly style
post-helper "Check out my new blog post!" --style Friendly

# Hype style
post-helper "Check out my new blog post!" --style Hype
```

### Emoji Levels

```bash
# Low emojis (0-1)
post-helper "Check out my new blog post!" --emoji Low

# Default emojis (1-3)
post-helper "Check out my new blog post!" --emoji Default

# High emojis (3-5)
post-helper "Check out my new blog post!" --emoji High
```

### Platform Selection

In interactive mode, select your platform to set character limits:

- **𝕏 Twitter** - 280 characters
- **🦋 Bluesky** - 300 characters
- **🐘 Mastodon** - 500 characters
- **📱 Threads** - 500 characters
- **💼 LinkedIn** - 3000 characters
- **📘 Facebook** - 63206 characters
- **✏️ Custom** - Set your own limit

The app remembers your preferred platform and custom lengths between sessions.

### Model Selection

```bash
# Specify model directly
post-helper "Check out my new blog post!" --model gpt-4o

# Interactive model picker (default when --model not specified)
post-helper "Check out my new blog post!"
```

### Combined Options

```bash
post-helper "Just shipped a new feature!" --style Hype --emoji High --model gpt-4o
```

### Piping Output

```bash
# Pipe improved tweet to clipboard (macOS)
post-helper "Check out my new blog post!" | pbcopy

# Pipe improved tweet to clipboard (Windows)
post-helper "Check out my new blog post!" | clip
```

## 🔧 CLI Options

| Option | Short | Description | Default |
|--------|-------|-------------|---------|
| `--style` | `-s` | Style/tone (Professional, Friendly, Hype) | Professional |
| `--emoji` | `-e` | Emoji level (Low, Default, High) | Default |
| `--model` | `-m` | AI model to use | Auto (gpt-5-mini) |
| `--url` | `-u` | URL to fetch and draft a tweet from | None |

## 🔐 Environment Variables

| Variable | Description |
|----------|-------------|
| `GH_TOKEN` | GitHub token with Copilot access (optional, uses CLI auth otherwise) |

### Optional `.env` for local development

If you prefer, you can set `GH_TOKEN` via an environment file in your shell/session (don’t commit it):

- Create a file named `.env` in the repo root
- Add:
	- `GH_TOKEN=...`

How you load `.env` depends on your shell and tooling. The app also works without it if you’re already authenticated with the GitHub Copilot CLI.

## 🏗️ .NET 10 commands (from source)

These are the modern equivalents you’d use instead of any `dnx`-style instructions.

### Build

```bash
dotnet build
```

### Run (project)

```bash
dotnet run --project .\PostHelper.Cli\PostHelper.Cli.csproj
```

### Run with arguments

```bash
dotnet run --project .\PostHelper.Cli\PostHelper.Cli.csproj -- "Check out my new blog post!" --style Friendly --emoji Default
```

### Pack & install as a local tool (optional)

```bash
dotnet pack -c Release
dotnet tool install --global --add-source .\PostHelper.Cli\bin\Release PostHelper
```

## 📦 Dependencies

- [GitHub.Copilot.SDK](https://www.nuget.org/packages/GitHub.Copilot.SDK) - Official Copilot SDK
- [Refractored.GitHub.Copilot.SDK.Helpers](https://www.nuget.org/packages/Refractored.GitHub.Copilot.SDK.Helpers) - CLI checker and model selection
- [Spectre.Console](https://spectreconsole.net/) - Beautiful console UI
- [TextCopy](https://www.nuget.org/packages/TextCopy) - Cross-platform clipboard

## 📄 License

MIT License - see [LICENSE](LICENSE) for details.
