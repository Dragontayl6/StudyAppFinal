
using System.Text.Json;

namespace StudyAppFinal;

public static class PresetStorage
{
    static string fileName = Path.Combine(
        FileSystem.AppDataDirectory,
        "MyPresets.json");

    public static async Task<List<StudyPreset>> LoadPresets()
    {
        if (!File.Exists(fileName))
        {
            return new List<StudyPreset>();
        }

        try
        {
            string json = await File.ReadAllTextAsync(fileName);

            return JsonSerializer.Deserialize<List<StudyPreset>>(json)
                ?? new List<StudyPreset>();
        }
        catch
        {
            return new List<StudyPreset>();
        }
    }

    public static async Task SavePresets(List<StudyPreset> presets)
    {
        string json = JsonSerializer.Serialize(
            presets,
            new JsonSerializerOptions { WriteIndented = true });

        await File.WriteAllTextAsync(fileName, json);
    }
}
