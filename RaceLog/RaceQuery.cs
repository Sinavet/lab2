namespace RaceLog;

public static class RaceQuery
{
    public const string AllTracks = "Все трассы";

    public static List<RaceResult> Apply(List<RaceResult> all, string text, string track)
    {
        string query = text.Trim();
        return all.Where(row => row.Driver.Contains(query, StringComparison.OrdinalIgnoreCase)
                && (track == AllTracks || row.Track == track))
            .OrderBy(row => row.Id)
            .ToList();
    }
}
