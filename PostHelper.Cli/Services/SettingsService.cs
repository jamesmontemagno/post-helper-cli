using System.Text.Json;
using PostHelper.Cli.Models;

namespace PostHelper.Cli.Services;

/// <summary>
/// Manages persistent user settings.
/// </summary>
public static class SettingsService
{
    private static readonly string SettingsFolder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "PostHelper");
    
    private static readonly string SettingsFile = Path.Combine(SettingsFolder, "settings.json");
    
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    /// <summary>
    /// Loads settings from disk.
    /// </summary>
    public static async Task<UserSettings> LoadAsync()
    {
        try
        {
            if (!File.Exists(SettingsFile))
                return new UserSettings();
            
            var json = await File.ReadAllTextAsync(SettingsFile);
            return JsonSerializer.Deserialize<UserSettings>(json, JsonOptions) ?? new UserSettings();
        }
        catch
        {
            return new UserSettings();
        }
    }

    /// <summary>
    /// Saves settings to disk.
    /// </summary>
    public static async Task SaveAsync(UserSettings settings)
    {
        try
        {
            Directory.CreateDirectory(SettingsFolder);
            var json = JsonSerializer.Serialize(settings, JsonOptions);
            await File.WriteAllTextAsync(SettingsFile, json);
        }
        catch
        {
            // Silently fail - settings are not critical
        }
    }
}
