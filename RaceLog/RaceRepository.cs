using Microsoft.Data.Sqlite;

namespace RaceLog;

public sealed class RaceRepository
{
    private readonly string connectionString;

    public RaceRepository(string path)
    {
        connectionString = new SqliteConnectionStringBuilder { DataSource = path }.ToString();
    }

    public void Initialize()
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            CREATE TABLE IF NOT EXISTS RaceResults (
                Id INTEGER PRIMARY KEY,
                Driver TEXT NOT NULL,
                Car TEXT NOT NULL,
                Track TEXT NOT NULL,
                LapSeconds INTEGER NOT NULL CHECK(LapSeconds BETWEEN 30 AND 600)
            );
            """;
        command.ExecuteNonQuery();
    }

    public List<RaceResult> GetAll()
    {
        var rows = new List<RaceResult>();
        using var connection = new SqliteConnection(connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT Id, Driver, Car, Track, LapSeconds FROM RaceResults ORDER BY Id;";
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            rows.Add(new RaceResult
            {
                Id = reader.GetInt64(0),
                Driver = reader.GetString(1),
                Car = reader.GetString(2),
                Track = reader.GetString(3),
                LapSeconds = reader.GetInt32(4)
            });
        }

        return rows;
    }

    public long Add(RaceResult row)
    {
        RaceRules.Validate(row);
        using var connection = new SqliteConnection(connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO RaceResults (Driver, Car, Track, LapSeconds)
            VALUES ($driver, $car, $track, $seconds);
            """;
        SetResultParameters(command, row);
        command.ExecuteNonQuery();

        using var identity = connection.CreateCommand();
        identity.CommandText = "SELECT last_insert_rowid();";
        return (long)identity.ExecuteScalar()!;
    }

    public void Update(RaceResult row)
    {
        RaceRules.Validate(row);
        using var connection = new SqliteConnection(connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            UPDATE RaceResults
            SET Driver = $driver, Car = $car, Track = $track, LapSeconds = $seconds
            WHERE Id = $id;
            """;
        command.Parameters.AddWithValue("$id", row.Id);
        SetResultParameters(command, row);
        EnsureMatchedRow(command, row.Id);
    }

    public void Delete(long id)
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM RaceResults WHERE Id = $id;";
        command.Parameters.AddWithValue("$id", id);
        EnsureMatchedRow(command, id);
    }

    public void ReplaceAll(List<RaceResult> rows)
    {
        RaceRules.ValidateImport(rows);
        using var connection = new SqliteConnection(connectionString);
        connection.Open();
        using var transaction = connection.BeginTransaction();

        using var delete = connection.CreateCommand();
        delete.Transaction = transaction;
        delete.CommandText = "DELETE FROM RaceResults;";
        delete.ExecuteNonQuery();

        foreach (RaceResult row in rows)
        {
            using var insert = connection.CreateCommand();
            insert.Transaction = transaction;
            insert.CommandText = """
                INSERT INTO RaceResults (Id, Driver, Car, Track, LapSeconds)
                VALUES ($id, $driver, $car, $track, $seconds);
                """;
            insert.Parameters.AddWithValue("$id", row.Id);
            SetResultParameters(insert, row);
            insert.ExecuteNonQuery();
        }

        transaction.Commit();
    }

    private static void SetResultParameters(SqliteCommand command, RaceResult row)
    {
        command.Parameters.AddWithValue("$driver", row.Driver.Trim());
        command.Parameters.AddWithValue("$car", row.Car);
        command.Parameters.AddWithValue("$track", row.Track);
        command.Parameters.AddWithValue("$seconds", row.LapSeconds);
    }

    private static void EnsureMatchedRow(SqliteCommand command, long id)
    {
        if (command.ExecuteNonQuery() != 1)
            throw new InvalidOperationException($"Запись Id {id} больше не существует. Обновите журнал.");
    }
}
