using System.Text.Json;
using PostHelper.Cli.Models;

namespace PostHelper.Cli.Services;

/// <summary>
/// Manages persistent history storage.
/// </summary>
public static class HistoryService
{
    private static readonly string HistoryFolder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "PostHelper");
    
    private static readonly string HistoryFile = Path.Combine(HistoryFolder, "history.json");
    
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    /// <summary>
    /// Loads history from disk.
    /// </summary>
    public static async Task<HistoryData> LoadAsync()
    {
        try
        {
            if (!File.Exists(HistoryFile))
                return new HistoryData();
            
            var json = await File.ReadAllTextAsync(HistoryFile);
            return JsonSerializer.Deserialize<HistoryData>(json, JsonOptions) ?? new HistoryData();
        }
        catch
        {
            return new HistoryData();
        }
    }

    /// <summary>
    /// Saves history to disk.
    /// </summary>
    public static async Task SaveAsync(HistoryData data)
    {
        try
        {
            Directory.CreateDirectory(HistoryFolder);
            var json = JsonSerializer.Serialize(data, JsonOptions);
            await File.WriteAllTextAsync(HistoryFile, json);
        }
        catch
        {
            // Silently fail - history is not critical
        }
    }

    /// <summary>
    /// Adds an item to history and saves.
    /// </summary>
    public static async Task AddAsync(HistoryItem item)
    {
        var data = await LoadAsync();
        data.Items.Add(item);
        
        // Keep last 100 items
        if (data.Items.Count > 100)
            data.Items = data.Items.TakeLast(100).ToList();
        
        await SaveAsync(data);
    }

    /// <summary>
    /// Gets the history file path for display.
    /// </summary>
    public static string GetHistoryFilePath() => HistoryFile;
}
