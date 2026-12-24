using System;
using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ProjectTracker.Services;

public class FileStorage
{
    private const string FilePath = "tracker.json";

    private readonly JsonSerializerOptions options = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping, // читаемая кириллица
        Converters = { new JsonStringEnumConverter() }         // статусы словами
    };

    public void Save(TaskTracker tracker)
    {
        try
        {
            File.WriteAllText(FilePath, JsonSerializer.Serialize(tracker, options));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Console.WriteLine($"Не удалось сохранить: {ex.Message}");
        }
    }

    public TaskTracker Load()
    {
        if (!File.Exists(FilePath)) return new TaskTracker();

        try
        {
            string json = File.ReadAllText(FilePath);
            return JsonSerializer.Deserialize<TaskTracker>(json, options) ?? new TaskTracker();
        }
        catch (JsonException)
        {
            File.Copy(FilePath, FilePath + ".bak", true); // копия повреждённого файла
            Console.WriteLine("Файл повреждён, создана копия tracker.json.bak.");
            return new TaskTracker();
        }
    }
}