using Microsoft.EntityFrameworkCore;

namespace _2.Data;

public static class StudyPlannerMigrations
{
    public const string LegacyBaselineId = "20261110000000_LegacyTasksBaseline";

    public static async Task BaselineExistingDatabaseAsync(StudyPlannerContext database)
    {
        await database.Database.OpenConnectionAsync();
        try
        {
            var connection = database.Database.GetDbConnection();
            await using var check = connection.CreateCommand();
            check.CommandText = """
                SELECT
                    EXISTS(SELECT 1 FROM sqlite_master WHERE type = 'table' AND name = 'Tasks'),
                    EXISTS(SELECT 1 FROM sqlite_master WHERE type = 'table' AND name = '__EFMigrationsHistory')
                """;

            await using var reader = await check.ExecuteReaderAsync();
            await reader.ReadAsync();
            var hasTasks = reader.GetBoolean(0);
            var hasHistory = reader.GetBoolean(1);
            await reader.CloseAsync();

            if (!hasTasks)
            {
                return;
            }

            if (hasHistory)
            {
                await using var history = connection.CreateCommand();
                history.CommandText = """
                    SELECT
                        EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = $baseline),
                        EXISTS(SELECT 1 FROM "__EFMigrationsHistory")
                    """;
                var baselineParameter = history.CreateParameter();
                baselineParameter.ParameterName = "$baseline";
                baselineParameter.Value = LegacyBaselineId;
                history.Parameters.Add(baselineParameter);

                await using var historyReader = await history.ExecuteReaderAsync();
                await historyReader.ReadAsync();
                var hasBaseline = historyReader.GetBoolean(0);
                var hasAppliedMigrations = historyReader.GetBoolean(1);
                await historyReader.CloseAsync();

                if (hasBaseline)
                {
                    return;
                }

                if (hasAppliedMigrations)
                {
                    throw new InvalidOperationException(
                        "The existing Tasks table has migration history but no StudyPlanner legacy baseline.");
                }
            }

            await using var baseline = connection.CreateCommand();
            baseline.CommandText = """
                CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
                    "MigrationId" TEXT NOT NULL CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY,
                    "ProductVersion" TEXT NOT NULL
                );
                INSERT OR IGNORE INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
                VALUES ($baseline, '10.0.15');
                """;
            var baselineId = baseline.CreateParameter();
            baselineId.ParameterName = "$baseline";
            baselineId.Value = LegacyBaselineId;
            baseline.Parameters.Add(baselineId);
            await baseline.ExecuteNonQueryAsync();
        }
        finally
        {
            await database.Database.CloseConnectionAsync();
        }
    }
}
