using System.Text.Json;
using Godot;

public static class SaveComponent
{
    private static readonly JsonSerializerOptions Options = new() {
        WriteIndented = true,
        IncludeFields = true
    };

    public static void Save<T>(T data, string path) {
        string json = JsonSerializer.Serialize(data, Options);
        using FileAccess file = FileAccess.Open(path, FileAccess.ModeFlags.Write);
        file?.StoreString(json);
    }

    public static T Load<T>(string path) {
        if (!FileAccess.FileExists(path)) {
			GD.PushError($"File not found: {path}");
    		return default;
		}

        using FileAccess file = FileAccess.Open(path, FileAccess.ModeFlags.Read);
        if (file == null) {
			GD.PushError($"Failed to open file: {path}");
    		return default;
		}

        return JsonSerializer.Deserialize<T>(file.GetAsText(), Options);
    }
}
