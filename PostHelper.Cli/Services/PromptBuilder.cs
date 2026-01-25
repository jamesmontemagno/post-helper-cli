using PostHelper.Cli.Models;

namespace PostHelper.Cli.Services;

/// <summary>
/// Builds the prompt for the Copilot API based on style and emoji level.
/// </summary>
public static class PromptBuilder
{
    public static string Build(string tweet, TweetStyle style, EmojiLevel emojiLevel, int maxLength = 280)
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

        return $"""
            You are a social media expert. Improve the following tweet/post to make it more engaging and impactful.

            Style: {styleDescription}
            Emoji guidance: {emojiGuidance}
            Character limit: {maxLength} characters

            CRITICAL RULES:
            1. The output MUST be {maxLength} characters or fewer.
            2. Output ONLY the improved tweet text - no explanations, quotes, or extra text.
            3. Preserve the core message and intent of the original.
            4. Make it compelling and shareable.
            5. Use line breaks to improve readability when it makes sense (e.g., separate a hook from details, or list items).

            Original tweet:
            {tweet}

            Improved tweet:
            """;
    }
}
