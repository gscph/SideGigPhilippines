using FluentAssertions;
using Microsoft.Data.SqlClient;
using SideGigPh.Tests.Integration.Support;
using Xunit;

namespace SideGigPh.Tests.Integration;

/// <summary>
/// <c>azure/wipe-user-data.sql</c>, the clean start before launch: on a database with sample workers, chats, reviews and
/// a landing page sign-up, a dry run deletes nothing; a real run empties every user table and keeps the trades, jobs,
/// answer lists, barangays, schema record and (unless asked) the sign-ups, with the foreign keys still trusted.
/// </summary>
public sealed class WipeUserDataTests
{
    private const string Confirm = "DELETE ALL USER DATA";
    private static readonly string[] Kept = ["Categories", "Services", "ConfigOptions", "Barangays", "SchemaChanges"];

    [IntegrationFact]
    public void DryRun_DeletesNothing_RealRun_KeepsOnlyWhatTheAppNeeds()
    {
        using var db = new TestDatabase();
        db.RunScript("002-seed.sql");
        db.RunScript("006-seed-search-ranking.sql");
        Execute(db, "INSERT dbo.EarlyAccessSignups (Email, Phone, CreatedAt, UpdatedAt) VALUES ('a@example.com', 'android', SYSDATETIMEOFFSET(), SYSDATETIMEOFFSET());");
        var before = Counts(db);
        before["Users"].Should().BePositive("the seeds made sample people");
        before["Reviews"].Should().BePositive();

        Wipe(db, confirm: "");
        Counts(db).Should().Equal(before, "a dry run deletes nothing");

        Wipe(db, confirm: Confirm);
        Wipe(db, confirm: Confirm); // safe to run again
        var after = Counts(db);
        foreach (var (table, rows) in after)
        {
            if (Kept.Contains(table) || table == "EarlyAccessSignups")
            {
                rows.Should().Be(before[table], $"{table} is kept");
            }
            else
            {
                rows.Should().Be(0, $"{table} holds user data");
            }
        }

        Scalar(db, "SELECT COUNT(*) FROM sys.foreign_keys WHERE is_not_trusted = 1 OR is_disabled = 1").Should().Be(0);

        Wipe(db, confirm: Confirm, keepEarlyAccess: false);
        Counts(db)["EarlyAccessSignups"].Should().Be(0);
    }

    private static void Wipe(TestDatabase db, string confirm, bool keepEarlyAccess = true)
    {
        var script = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "azure", "wipe-user-data.sql"));
        script = Replace(script, "DECLARE @Confirm nvarchar(40) = N'';", $"DECLARE @Confirm nvarchar(40) = N'{confirm}';");
        script = Replace(script, "DECLARE @KeepEarlyAccess bit = 1;", $"DECLARE @KeepEarlyAccess bit = {(keepEarlyAccess ? 1 : 0)};");
        Execute(db, script);
    }

    private static string Replace(string script, string line, string with)
    {
        script.Should().Contain(line, "the test sets the script's own settings line");
        return script.Replace(line, with, StringComparison.Ordinal);
    }

    private static Dictionary<string, long> Counts(TestDatabase db)
    {
        var tables = new List<string>();
        using (var connection = Open(db))
        using (var command = new SqlCommand("SELECT name FROM sys.tables WHERE schema_id = SCHEMA_ID('dbo') ORDER BY name", connection))
        using (var reader = command.ExecuteReader())
        {
            while (reader.Read())
            {
                tables.Add(reader.GetString(0));
            }
        }

        return tables.ToDictionary(t => t, t => Scalar(db, $"SELECT COUNT_BIG(*) FROM dbo.[{t}]"));
    }

    private static long Scalar(TestDatabase db, string sql)
    {
        using var connection = Open(db);
        using var command = new SqlCommand(sql, connection);
        return Convert.ToInt64(command.ExecuteScalar());
    }

    private static void Execute(TestDatabase db, string sql)
    {
        using var connection = Open(db);
        using var command = new SqlCommand(sql, connection) { CommandTimeout = 120 };
        command.ExecuteNonQuery();
    }

    private static SqlConnection Open(TestDatabase db)
    {
        var connection = new SqlConnection(db.ConnectionString);
        connection.Open();
        return connection;
    }
}
