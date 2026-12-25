using System.Text.Json;
using System.Xml;
using System.Xml.Serialization;

namespace RaceLog;

public static class RaceTransfer
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };
    private static readonly XmlSerializer XmlSerializer = new(typeof(List<RaceResult>));

    public static void SaveJson(string path, List<RaceResult> rows)
    {
        File.WriteAllText(path, JsonSerializer.Serialize(rows, JsonOptions));
    }

    public static void SaveXml(string path, List<RaceResult> rows)
    {
        using var stream = File.Create(path);
        XmlSerializer.Serialize(stream, rows);
    }

    public static List<RaceResult> LoadJson(string path)
    {
        var rows = JsonSerializer.Deserialize<List<RaceResult>>(File.ReadAllText(path), JsonOptions)
            ?? throw new InvalidDataException("В копии отсутствует список заездов.");
        RaceRules.ValidateImport(rows);
        return rows;
    }

    public static List<RaceResult> LoadXml(string path)
    {
        var settings = new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null };
        using var reader = XmlReader.Create(path, settings);
        var rows = XmlSerializer.Deserialize(reader) as List<RaceResult>
            ?? throw new InvalidDataException("В копии отсутствует список заездов.");
        RaceRules.ValidateImport(rows);
        return rows;
    }
}
