namespace RaceLog;

public static class RaceRules
{
    public const int MinLapSeconds = 30;
    public const int MaxLapSeconds = 600;
    public static IReadOnlyList<string> Cars { get; } = ["Street", "Sport", "Prototype"];
    public static IReadOnlyList<string> Tracks { get; } = ["Учебный овал", "Городское кольцо", "Спринт"];

    public static void Validate(RaceResult row)
    {
        ArgumentNullException.ThrowIfNull(row);
        if (string.IsNullOrWhiteSpace(row.Driver))
            throw new ArgumentException("Введите имя пилота.");
        if (!Cars.Contains(row.Car))
            throw new ArgumentException("Выберите автомобиль из списка.");
        if (!Tracks.Contains(row.Track))
            throw new ArgumentException("Выберите трассу из списка.");
        if (row.LapSeconds is < MinLapSeconds or > MaxLapSeconds)
            throw new ArgumentException($"Время круга должно быть от {MinLapSeconds} до {MaxLapSeconds} секунд.");
    }

    public static void ValidateImport(List<RaceResult> rows)
    {
        ArgumentNullException.ThrowIfNull(rows);
        var ids = new HashSet<long>();
        foreach (RaceResult row in rows)
        {
            Validate(row);
            if (row.Id <= 0)
                throw new ArgumentException("В копии найден неположительный Id.");
            if (!ids.Add(row.Id))
                throw new ArgumentException($"В копии повторяется Id {row.Id}.");
        }
    }
}
