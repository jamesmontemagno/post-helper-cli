using PostHelper.Cli.Models;

namespace PostHelper.Cli.Services;

/// <summary>
/// Service for managing platform settings and max length configurations.
/// </summary>
public static class PlatformService
{
    /// <summary>
    /// Gets the effective max length for a given platform.
    /// </summary>
    public static int GetMaxLength(Platform platform, int customMaxLength)
    {
        if (platform == Platform.Custom)
        {
            return customMaxLength > 0 ? customMaxLength : 280;
        }
        
        return platform.GetDefaultLimit();
    }

    /// <summary>
    /// Validates if content exceeds max length.
    /// </summary>
    public static bool ExceedsMaxLength(string content, int maxLength)
    {
        return content.Length > maxLength;
    }

    /// <summary>
    /// Gets characters remaining until limit.
    /// </summary>
    public static int GetCharactersRemaining(string content, int maxLength)
    {
        return Math.Max(0, maxLength - content.Length);
    }

    /// <summary>
    /// Gets a warning message if content is close to or over the limit.
    /// </summary>
    public static string? GetLengthWarning(string content, int maxLength)
    {
        var length = content.Length;
        if (length > maxLength)
        {
            return $"Exceeds limit by {length - maxLength} characters";
        }
        
        var remaining = maxLength - length;
        if (remaining <= 20)
        {
            return $"Only {remaining} characters remaining";
        }
        
        return null;
    }
}
