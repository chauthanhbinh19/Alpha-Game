using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using MySqlConnector;
using UnityEngine;

namespace Game.Editor.Database
{
    internal sealed class SeederFile
    {
        public string Name { get; set; }
        public string FilePath { get; set; }
        public long Length { get; set; }

        public bool IsEmpty
        {
            get { return Length == 0; }
        }
    }

    internal sealed class SeederCheckpoint
    {
        public string Checksum { get; set; }
        public long LastStatement { get; set; }
    }

    internal sealed class SeederBatch
    {
        public string CommandText { get; set; }
        public int FirstStatement { get; set; }
        public int LastStatement { get; set; }
        public long BytesRead { get; set; }
    }

    internal static class SeederRunner
    {
        private const string SeederTableName = "schema_seeders";
        private const string SeederProgressTableName = "schema_seeder_progress";
        private const int MaxConnectionAttempts = 5;

        private static string SeederDirectory
        {
            get { return Path.Combine(Application.dataPath, "Scripts", "Database", "Seeders"); }
        }

        public static List<SeederFile> ReadSeeders()
        {
            if (!Directory.Exists(SeederDirectory))
                throw new DirectoryNotFoundException("Seeder folder not found: " + SeederDirectory);

            return Directory.GetFiles(SeederDirectory, "*.sql", SearchOption.TopDirectoryOnly)
                .Select(path => new SeederFile
                {
                    Name = Path.GetFileName(path),
                    FilePath = path,
                    Length = new FileInfo(path).Length
                })
                .OrderBy(seeder => GetSequence(seeder.Name))
                .ThenBy(seeder => seeder.Name, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        public static List<string> ApplyPendingSeeders(
            Action<string, string, float> onSeederProgress = null,
            Action<string> onSeederApplied = null)
        {
            List<SeederFile> seeders = ReadSeeders();
            if (!seeders.Any(seeder => !seeder.IsEmpty))
                return new List<string>();

            var appliedSeeders = new List<string>();
            Dictionary<string, string> applied;
            Dictionary<string, SeederCheckpoint> checkpoints;
            var connectionStringBuilder =
                new MySqlConnectionStringBuilder(DatabaseConfig.ConnectionString)
                {
                    DefaultCommandTimeout = 1800,
                    Pooling = false,
                    MinimumPoolSize = 0
                };
            string connectionString = connectionStringBuilder.ConnectionString;

            SeederFile firstPendingSeeder = seeders.First(seeder => !seeder.IsEmpty);
            using (MySqlConnection connection = OpenConnectionWithRetry(
                connectionString,
                firstPendingSeeder.Name,
                onSeederProgress))
            {
                EnsureSeederTable(connection);
                applied = ReadAppliedSeeders(connection);
                checkpoints = ReadSeederCheckpoints(connection);
            }

            foreach (SeederFile seeder in seeders)
            {
                string checksum;
                try
                {
                    checksum = CalculateChecksum(
                        seeder.FilePath,
                        progress =>
                        {
                            if (onSeederProgress != null)
                                onSeederProgress(seeder.Name, "Checking file", progress);
                        });
                }
                catch (Exception exception)
                {
                    throw new InvalidOperationException(
                        "Failed checking seeder file: " + seeder.Name + ".",
                        exception);
                }

                string appliedChecksum;
                if (applied.TryGetValue(seeder.Name, out appliedChecksum))
                {
                    if (!string.Equals(appliedChecksum, checksum, StringComparison.OrdinalIgnoreCase))
                    {
                        throw new InvalidOperationException(
                            "Applied seeder was changed: " + seeder.Name
                            + ". Create a new seeder instead.");
                    }

                    continue;
                }

                if (seeder.IsEmpty)
                    continue;

                bool requiresSingleAttempt;
                bool canResumeByBatch =
                    CanResumeByBatch(seeder.FilePath, out requiresSingleAttempt);
                SeederCheckpoint checkpoint;
                checkpoints.TryGetValue(seeder.Name, out checkpoint);
                if (checkpoint != null
                    && !string.Equals(
                        checkpoint.Checksum,
                        checksum,
                        StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException(
                        "The seeder changed after a partial run: " + seeder.Name
                        + ". Restore the original file. If it cannot be restored, reconcile the "
                        + "already committed batches before removing its checkpoint.");
                }

                if (canResumeByBatch)
                {
                    ApplyResumableSeeder(
                        seeder,
                        checksum,
                        checkpoint == null ? 0 : checkpoint.LastStatement,
                        connectionString,
                        onSeederProgress);
                }
                else
                {
                    ApplyWholeSeederWithRetry(
                        seeder,
                        checksum,
                        connectionString,
                        onSeederProgress,
                        requiresSingleAttempt ? 1 : MaxConnectionAttempts);
                }

                appliedSeeders.Add(seeder.Name);
                applied[seeder.Name] = checksum;
                checkpoints.Remove(seeder.Name);
                if (onSeederProgress != null)
                    onSeederProgress(seeder.Name, "Completed", 1f);
                if (onSeederApplied != null)
                    onSeederApplied(seeder.Name);
            }

            return appliedSeeders;
        }

        private static void ApplyResumableSeeder(
            SeederFile seeder,
            string checksum,
            long lastCompletedStatement,
            string connectionString,
            Action<string, string, float> onSeederProgress)
        {
            MySqlConnection connection = OpenConnectionWithRetry(
                connectionString,
                seeder.Name,
                onSeederProgress);

            try
            {
                if (onSeederProgress != null)
                    onSeederProgress(seeder.Name, "Executing", 0f);

                foreach (SeederBatch batch in ReadSeederBatches(seeder, lastCompletedStatement))
                {
                    ExecuteCheckpointedBatch(
                        ref connection,
                        connectionString,
                        seeder,
                        checksum,
                        batch,
                        ref lastCompletedStatement,
                        onSeederProgress);
                    ReportExecutionProgress(onSeederProgress, seeder, batch.BytesRead);
                }

                FinalizeResumableSeeder(
                    ref connection,
                    connectionString,
                    seeder,
                    checksum,
                    onSeederProgress);
            }
            finally
            {
                CloseConnection(ref connection);
            }
        }

        private static void ExecuteCheckpointedBatch(
            ref MySqlConnection connection,
            string connectionString,
            SeederFile seeder,
            string checksum,
            SeederBatch batch,
            ref long lastCompletedStatement,
            Action<string, string, float> onSeederProgress)
        {
            Exception lastException = null;
            for (int attempt = 1; attempt <= MaxConnectionAttempts; attempt++)
            {
                try
                {
                    if (connection == null || connection.State != System.Data.ConnectionState.Open)
                    {
                        CloseConnection(ref connection);
                        connection = OpenConnection(connectionString);
                    }

                    SeederCheckpoint persistedCheckpoint =
                        ReadSeederCheckpoint(connection, seeder.Name);
                    long persistedStatement = persistedCheckpoint == null
                        ? 0
                        : persistedCheckpoint.LastStatement;

                    if (persistedCheckpoint != null
                        && !string.Equals(
                            persistedCheckpoint.Checksum,
                            checksum,
                            StringComparison.OrdinalIgnoreCase))
                    {
                        throw new InvalidOperationException(
                            "The seeder changed after a partial run: " + seeder.Name
                            + ". Restore the original file. If it cannot be restored, reconcile "
                            + "the already committed batches before removing its checkpoint.");
                    }

                    if (persistedStatement >= batch.LastStatement)
                    {
                        lastCompletedStatement = persistedStatement;
                        return;
                    }

                    if (persistedStatement != lastCompletedStatement)
                    {
                        throw new InvalidOperationException(
                            "The seeder checkpoint is out of sequence for " + seeder.Name + ".");
                    }

                    using (MySqlTransaction transaction = connection.BeginTransaction())
                    {
                        ExecuteBatch(
                            connection,
                            transaction,
                            seeder.Name,
                            batch.CommandText,
                            batch.FirstStatement,
                            batch.LastStatement);
                        SaveSeederCheckpoint(
                            connection,
                            transaction,
                            seeder.Name,
                            checksum,
                            batch.LastStatement);
                        transaction.Commit();
                    }

                    lastCompletedStatement = batch.LastStatement;
                    return;
                }
                catch (Exception exception)
                {
                    if (!IsTransientConnectionError(exception))
                    {
                        throw new InvalidOperationException(
                            "Failed applying " + seeder.Name + " at SQL statements "
                            + batch.FirstStatement + "-" + batch.LastStatement
                            + ". Earlier batches may already be committed. Rerun the unchanged "
                            + "file to resume; before editing it, reconcile those committed batches.",
                            exception);
                    }

                    lastException = exception;
                    CloseConnection(ref connection);

                    if (attempt < MaxConnectionAttempts && onSeederProgress != null)
                    {
                        onSeederProgress(
                            seeder.Name,
                            "Reconnecting (attempt " + (attempt + 1) + "/"
                            + MaxConnectionAttempts + ")",
                            0f);
                    }
                }
            }

            throw new InvalidOperationException(
                "Failed applying " + seeder.Name + " at SQL statements "
                + batch.FirstStatement + "-" + batch.LastStatement + " after "
                + MaxConnectionAttempts + " connection attempts. Earlier batches are saved; "
                + "run the seeder again to resume from its last checkpoint.",
                lastException);
        }

        private static void FinalizeResumableSeeder(
            ref MySqlConnection connection,
            string connectionString,
            SeederFile seeder,
            string checksum,
            Action<string, string, float> onSeederProgress)
        {
            Exception lastException = null;
            for (int attempt = 1; attempt <= MaxConnectionAttempts; attempt++)
            {
                try
                {
                    if (connection == null || connection.State != System.Data.ConnectionState.Open)
                    {
                        CloseConnection(ref connection);
                        connection = OpenConnection(connectionString);
                    }

                    string appliedChecksum = ReadAppliedSeederChecksum(connection, seeder.Name);
                    if (appliedChecksum != null)
                    {
                        if (!string.Equals(
                            appliedChecksum,
                            checksum,
                            StringComparison.OrdinalIgnoreCase))
                        {
                            throw new InvalidOperationException(
                                "Applied seeder checksum does not match: " + seeder.Name + ".");
                        }

                        return;
                    }

                    using (MySqlTransaction transaction = connection.BeginTransaction())
                    {
                        RecordAppliedSeeder(connection, transaction, seeder.Name, checksum);
                        DeleteSeederCheckpoint(connection, transaction, seeder.Name);
                        transaction.Commit();
                    }

                    return;
                }
                catch (Exception exception)
                {
                    if (!IsTransientConnectionError(exception))
                    {
                        throw new InvalidOperationException(
                            "Failed recording the completed seeder: " + seeder.Name + ".",
                            exception);
                    }

                    lastException = exception;
                    CloseConnection(ref connection);

                    if (attempt < MaxConnectionAttempts && onSeederProgress != null)
                    {
                        onSeederProgress(
                            seeder.Name,
                            "Reconnecting to record completion (attempt "
                            + (attempt + 1) + "/" + MaxConnectionAttempts + ")",
                            0.99f);
                    }
                }
            }

            throw new InvalidOperationException(
                "Failed recording the completed seeder after " + MaxConnectionAttempts
                + " connection attempts: " + seeder.Name
                + ". Its SQL batches are checkpointed; run the seeder again to finish.",
                lastException);
        }

        private static void ApplyWholeSeederWithRetry(
            SeederFile seeder,
            string checksum,
            string connectionString,
            Action<string, string, float> onSeederProgress,
            int maxAttempts)
        {
            Exception lastException = null;
            bool stopAfterExecutionFailure = maxAttempts == 1;
            int attemptLimit = stopAfterExecutionFailure
                ? MaxConnectionAttempts
                : maxAttempts;
            int attemptsUsed = 0;
            bool failedAfterExecutionStarted = false;
            for (int attempt = 1; attempt <= attemptLimit; attempt++)
            {
                bool executionStarted = false;
                attemptsUsed = attempt;
                try
                {
                    using (var connection = OpenConnection(connectionString))
                    {
                        string appliedChecksum = ReadAppliedSeederChecksum(connection, seeder.Name);
                        if (appliedChecksum != null)
                        {
                            if (!string.Equals(
                                appliedChecksum,
                                checksum,
                                StringComparison.OrdinalIgnoreCase))
                            {
                                throw new InvalidOperationException(
                                    "Applied seeder checksum does not match: " + seeder.Name + ".");
                            }

                            return;
                        }

                        using (MySqlTransaction transaction = connection.BeginTransaction())
                        {
                            if (onSeederProgress != null)
                            {
                                string phase = attempt == 1
                                    ? "Executing"
                                    : "Restarting file (attempt " + attempt + "/"
                                        + attemptLimit + ")";
                                onSeederProgress(seeder.Name, phase, 0f);
                            }

                            foreach (SeederBatch batch in ReadSeederBatches(seeder, 0))
                            {
                                executionStarted = true;
                                ExecuteBatch(
                                    connection,
                                    transaction,
                                    seeder.Name,
                                    batch.CommandText,
                                    batch.FirstStatement,
                                    batch.LastStatement);
                                ReportExecutionProgress(onSeederProgress, seeder, batch.BytesRead);
                            }

                            RecordAppliedSeeder(connection, transaction, seeder.Name, checksum);
                            transaction.Commit();
                        }
                    }

                    return;
                }
                catch (Exception exception)
                {
                    if (!IsTransientConnectionError(exception))
                    {
                        throw new InvalidOperationException(
                            "Failed applying seeder: " + seeder.Name + ".",
                            exception);
                    }

                    lastException = exception;
                    if (stopAfterExecutionFailure && executionStarted)
                    {
                        failedAfterExecutionStarted = true;
                        break;
                    }

                    if (attempt >= attemptLimit)
                        break;

                    if (onSeederProgress != null)
                    {
                        string phase = stopAfterExecutionFailure
                            ? "Connecting (attempt " + (attempt + 1) + "/" + attemptLimit
                                + ") before non-resumable SQL"
                            : "Reconnecting (attempt " + (attempt + 1) + "/" + attemptLimit
                                + "); restarting this file";
                        onSeederProgress(seeder.Name, phase, 0f);
                    }
                }
            }

            string retryMessage = failedAfterExecutionStarted
                ? " Automatic retry is disabled because this file contains DDL, transaction "
                    + "control, or another operation that may have partially committed changes."
                : stopAfterExecutionFailure
                    ? " Connection retries were exhausted before the file could run."
                    : " The file was restarted on each attempt.";
            throw new InvalidOperationException(
                "Connection failed while applying seeder " + seeder.Name + " after "
                + attemptsUsed + " attempt(s)." + retryMessage,
                lastException);
        }

        private static IEnumerable<SeederBatch> ReadSeederBatches(
            SeederFile seeder,
            long skipThroughStatement)
        {
            const int maxBatchStatements = 100;
            const int maxBatchLength = 1000000;
            var batch = new StringBuilder();
            int statementNumber = 0;
            int batchStart = 0;
            int batchStatementCount = 0;

            using (var reader = new StreamReader(seeder.FilePath, Encoding.UTF8, true))
            {
                foreach (string statement in SplitStatements(reader))
                {
                    statementNumber++;
                    if (statementNumber <= skipThroughStatement)
                        continue;

                    string commandText = statement + ";" + Environment.NewLine;
                    if (batchStatementCount > 0
                        && (batchStatementCount >= maxBatchStatements
                            || batch.Length + commandText.Length > maxBatchLength))
                    {
                        yield return new SeederBatch
                        {
                            CommandText = batch.ToString(),
                            FirstStatement = batchStart,
                            LastStatement = statementNumber - 1,
                            BytesRead = reader.BaseStream.Position
                        };
                        batch.Length = 0;
                        batchStatementCount = 0;
                    }

                    if (batchStatementCount == 0)
                        batchStart = statementNumber;

                    batch.Append(commandText);
                    batchStatementCount++;
                }

                if (batchStatementCount > 0)
                {
                    yield return new SeederBatch
                    {
                        CommandText = batch.ToString(),
                        FirstStatement = batchStart,
                        LastStatement = statementNumber,
                        BytesRead = reader.BaseStream.Position
                    };
                }
            }
        }

        private static bool CanResumeByBatch(string filePath, out bool requiresSingleAttempt)
        {
            bool canResume = true;
            requiresSingleAttempt = false;
            using (var reader = new StreamReader(filePath, Encoding.UTF8, true))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string trimmed = line.TrimStart();
                    if (line.IndexOf('@') >= 0)
                        canResume = false;

                    if (trimmed.StartsWith("DELIMITER ", StringComparison.OrdinalIgnoreCase))
                    {
                        canResume = false;
                        requiresSingleAttempt = true;
                    }
                }
            }

            using (var reader = new StreamReader(filePath, Encoding.UTF8, true))
            {
                foreach (string statement in SplitStatements(reader))
                {
                    string keyword = GetLeadingSqlKeyword(statement);
                    if (keyword == "CREATE"
                        || keyword == "ALTER"
                        || keyword == "DROP"
                        || keyword == "TRUNCATE"
                        || keyword == "RENAME"
                        || keyword == "GRANT"
                        || keyword == "REVOKE")
                    {
                        requiresSingleAttempt = true;
                        canResume = false;
                    }
                    else if (keyword == "CALL"
                        || keyword == "SET"
                        || keyword == "USE"
                        || keyword == "PREPARE"
                        || keyword == "EXECUTE"
                        || keyword == "DEALLOCATE"
                        || keyword == "START"
                        || keyword == "COMMIT"
                        || keyword == "ROLLBACK"
                        || keyword == "LOCK"
                        || keyword == "UNLOCK"
                        || keyword == "FLUSH"
                        || keyword == "ANALYZE"
                        || keyword == "OPTIMIZE"
                        || keyword == "REPAIR"
                        || keyword == "LOAD")
                    {
                        canResume = false;
                        if (keyword != "SET")
                            requiresSingleAttempt = true;
                    }
                }
            }

            return canResume;
        }

        private static string GetLeadingSqlKeyword(string statement)
        {
            int index = 0;
            while (index < statement.Length)
            {
                if (char.IsWhiteSpace(statement[index]))
                {
                    index++;
                    continue;
                }

                if (statement[index] == '#')
                {
                    int lineEnd = statement.IndexOf('\n', index + 1);
                    if (lineEnd < 0)
                        return string.Empty;

                    index = lineEnd + 1;
                    continue;
                }

                if (statement[index] == '-'
                    && index + 1 < statement.Length
                    && statement[index + 1] == '-')
                {
                    int lineEnd = statement.IndexOf('\n', index + 2);
                    if (lineEnd < 0)
                        return string.Empty;

                    index = lineEnd + 1;
                    continue;
                }

                if (statement[index] == '/'
                    && index + 1 < statement.Length
                    && statement[index + 1] == '*')
                {
                    int commentEnd = statement.IndexOf("*/", index + 2, StringComparison.Ordinal);
                    if (commentEnd < 0)
                        return string.Empty;

                    index = commentEnd + 2;
                    continue;
                }

                break;
            }

            int keywordStart = index;
            while (index < statement.Length && char.IsLetter(statement[index]))
                index++;

            return statement.Substring(keywordStart, index - keywordStart)
                .ToUpperInvariant();
        }

        private static MySqlConnection OpenConnection(string connectionString)
        {
            var connection = new MySqlConnection(connectionString);
            try
            {
                connection.Open();
                return connection;
            }
            catch
            {
                connection.Dispose();
                throw;
            }
        }

        private static MySqlConnection OpenConnectionWithRetry(
            string connectionString,
            string seederName,
            Action<string, string, float> onSeederProgress)
        {
            Exception lastException = null;
            for (int attempt = 1; attempt <= MaxConnectionAttempts; attempt++)
            {
                try
                {
                    return OpenConnection(connectionString);
                }
                catch (Exception exception)
                {
                    if (!IsTransientConnectionError(exception))
                        throw;

                    lastException = exception;
                    if (attempt < MaxConnectionAttempts && onSeederProgress != null)
                    {
                        onSeederProgress(
                            seederName,
                            "Connecting (attempt " + (attempt + 1) + "/"
                            + MaxConnectionAttempts + ")",
                            0f);
                    }
                }
            }

            throw new InvalidOperationException(
                "Could not connect while applying seeder " + seederName + " after "
                + MaxConnectionAttempts + " attempts.",
                lastException);
        }

        private static void CloseConnection(ref MySqlConnection connection)
        {
            if (connection == null)
                return;

            connection.Dispose();
            connection = null;
        }

        private static bool IsTransientConnectionError(Exception exception)
        {
            if (exception == null)
                return false;

            if (exception is MySqlException)
            {
                var mySqlException = (MySqlException)exception;
                if (mySqlException.IsTransient)
                    return true;
            }

            if (exception is IOException
                || exception is SocketException
                || exception is TimeoutException)
            {
                return true;
            }

            var aggregateException = exception as AggregateException;
            if (aggregateException != null)
            {
                return aggregateException.InnerExceptions.Any(IsTransientConnectionError);
            }

            return IsTransientConnectionError(exception.InnerException);
        }

        private static void EnsureSeederTable(MySqlConnection connection)
        {
            const string sql = @"
                CREATE TABLE IF NOT EXISTS `schema_seeders` (
                    `file_name` VARCHAR(255) NOT NULL PRIMARY KEY,
                    `checksum` CHAR(64) NOT NULL,
                    `applied_at` TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
                ) ENGINE=InnoDB";

            using (var command = new MySqlCommand(sql, connection))
                command.ExecuteNonQuery();

            const string progressSql = @"
                CREATE TABLE IF NOT EXISTS `schema_seeder_progress` (
                    `file_name` VARCHAR(255) NOT NULL PRIMARY KEY,
                    `checksum` CHAR(64) NOT NULL,
                    `last_statement` BIGINT UNSIGNED NOT NULL DEFAULT 0,
                    `updated_at` TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
                        ON UPDATE CURRENT_TIMESTAMP
                ) ENGINE=InnoDB";

            using (var command = new MySqlCommand(progressSql, connection))
                command.ExecuteNonQuery();
        }

        private static Dictionary<string, string> ReadAppliedSeeders(MySqlConnection connection)
        {
            var applied = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            string sql = "SELECT `file_name`, `checksum` FROM `" + SeederTableName + "`";

            using (var command = new MySqlCommand(sql, connection))
            using (MySqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    string fileName = reader.GetString(reader.GetOrdinal("file_name"));
                    string checksum = reader.GetString(reader.GetOrdinal("checksum"));
                    applied.Add(fileName, checksum);
                }
            }

            return applied;
        }

        private static Dictionary<string, SeederCheckpoint> ReadSeederCheckpoints(
            MySqlConnection connection)
        {
            var checkpoints =
                new Dictionary<string, SeederCheckpoint>(StringComparer.OrdinalIgnoreCase);
            string sql = "SELECT `file_name`, `checksum`, `last_statement` FROM `"
                + SeederProgressTableName + "`";

            using (var command = new MySqlCommand(sql, connection))
            using (MySqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    string fileName = reader.GetString(reader.GetOrdinal("file_name"));
                    checkpoints.Add(fileName, new SeederCheckpoint
                    {
                        Checksum = reader.GetString(reader.GetOrdinal("checksum")),
                        LastStatement = reader.GetInt64(reader.GetOrdinal("last_statement"))
                    });
                }
            }

            return checkpoints;
        }

        private static SeederCheckpoint ReadSeederCheckpoint(
            MySqlConnection connection,
            string fileName)
        {
            string sql = "SELECT `checksum`, `last_statement` FROM `"
                + SeederProgressTableName + "` WHERE `file_name` = @fileName";
            using (var command = new MySqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@fileName", fileName);
                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                        return null;

                    return new SeederCheckpoint
                    {
                        Checksum = reader.GetString(reader.GetOrdinal("checksum")),
                        LastStatement = reader.GetInt64(reader.GetOrdinal("last_statement"))
                    };
                }
            }
        }

        private static void SaveSeederCheckpoint(
            MySqlConnection connection,
            MySqlTransaction transaction,
            string fileName,
            string checksum,
            long lastStatement)
        {
            string sql = "INSERT INTO `" + SeederProgressTableName + "` "
                + "(`file_name`, `checksum`, `last_statement`) "
                + "VALUES (@fileName, @checksum, @lastStatement) "
                + "ON DUPLICATE KEY UPDATE `checksum` = VALUES(`checksum`), "
                + "`last_statement` = VALUES(`last_statement`)";

            using (var command = new MySqlCommand(sql, connection))
            {
                command.Transaction = transaction;
                command.Parameters.AddWithValue("@fileName", fileName);
                command.Parameters.AddWithValue("@checksum", checksum);
                command.Parameters.AddWithValue("@lastStatement", lastStatement);
                command.ExecuteNonQuery();
            }
        }

        private static void DeleteSeederCheckpoint(
            MySqlConnection connection,
            MySqlTransaction transaction,
            string fileName)
        {
            string sql = "DELETE FROM `" + SeederProgressTableName + "` "
                + "WHERE `file_name` = @fileName";
            using (var command = new MySqlCommand(sql, connection))
            {
                command.Transaction = transaction;
                command.Parameters.AddWithValue("@fileName", fileName);
                command.ExecuteNonQuery();
            }
        }

        private static string ReadAppliedSeederChecksum(
            MySqlConnection connection,
            string fileName)
        {
            string sql = "SELECT `checksum` FROM `" + SeederTableName
                + "` WHERE `file_name` = @fileName";
            using (var command = new MySqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@fileName", fileName);
                object result = command.ExecuteScalar();
                return result == null || result == DBNull.Value
                    ? null
                    : Convert.ToString(result);
            }
        }

        private static void RecordAppliedSeeder(
            MySqlConnection connection,
            MySqlTransaction transaction,
            string fileName,
            string checksum)
        {
            const string sql = @"
                INSERT INTO `schema_seeders` (`file_name`, `checksum`)
                VALUES (@fileName, @checksum)";

            using (var command = new MySqlCommand(sql, connection))
            {
                command.Transaction = transaction;
                command.Parameters.AddWithValue("@fileName", fileName);
                command.Parameters.AddWithValue("@checksum", checksum);
                command.ExecuteNonQuery();
            }
        }

        private static string CalculateChecksum(string filePath, Action<float> onProgress)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                using (FileStream stream = File.OpenRead(filePath))
                {
                    long length = stream.Length;
                    byte[] buffer = new byte[81920];
                    int bytesRead;
                    int lastReportedPercent = -1;
                    while ((bytesRead = stream.Read(buffer, 0, buffer.Length)) > 0)
                    {
                        sha256.TransformBlock(buffer, 0, bytesRead, buffer, 0);
                        if (onProgress != null)
                        {
                            float progress = length == 0
                                ? 1f
                                : (float)(stream.Position / (double)length);
                            int percent = (int)(progress * 100f);
                            if (percent > lastReportedPercent)
                            {
                                onProgress(progress);
                                lastReportedPercent = percent;
                            }
                        }
                    }

                    sha256.TransformFinalBlock(new byte[0], 0, 0);
                    if (length == 0 && onProgress != null)
                        onProgress(1f);

                    return BitConverter.ToString(sha256.Hash).Replace("-", string.Empty);
                }
            }
        }

        private static void ReportExecutionProgress(
            Action<string, string, float> onSeederProgress,
            SeederFile seeder,
            long bytesRead)
        {
            if (onSeederProgress == null)
                return;

            float progress = seeder.Length == 0
                ? 1f
                : (float)Math.Min(0.99, bytesRead / (double)seeder.Length);
            onSeederProgress(seeder.Name, "Executing", progress);
        }

        private static int GetSequence(string fileName)
        {
            Match match = Regex.Match(fileName, @"^seed(?:er)?-(\d+)", RegexOptions.IgnoreCase);
            int sequence;
            return match.Success && int.TryParse(match.Groups[1].Value, out sequence)
                ? sequence
                : int.MaxValue;
        }

        private static void ExecuteBatch(
            MySqlConnection connection,
            MySqlTransaction transaction,
            string seederName,
            string commandText,
            int firstStatement,
            int lastStatement)
        {
            try
            {
                using (var command = new MySqlCommand(commandText, connection))
                {
                    command.Transaction = transaction;
                    command.ExecuteNonQuery();
                }
            }
            catch (Exception exception)
            {
                throw new InvalidOperationException(
                    "Failed applying " + seederName
                    + " at SQL statements " + firstStatement + "-" + lastStatement + ".",
                    exception);
            }
        }

        private static IEnumerable<string> SplitStatements(TextReader reader)
        {
            var statement = new StringBuilder();
            char quote = '\0';
            bool lineComment = false;
            bool blockComment = false;
            string delimiter = ";";
            string line;

            while ((line = reader.ReadLine()) != null)
            {
                string trimmedLine = line.Trim();
                if (trimmedLine.StartsWith("DELIMITER ", StringComparison.OrdinalIgnoreCase)
                    && quote == '\0'
                    && !lineComment
                    && !blockComment
                    && !HasSqlContent(statement.ToString()))
                {
                    delimiter = trimmedLine.Substring("DELIMITER ".Length).Trim();
                    if (delimiter.Length == 0)
                        throw new FormatException("A SQL DELIMITER directive cannot be empty.");

                    continue;
                }

                for (int i = 0; i < line.Length; i++)
                {
                    char current = line[i];
                    char next = i + 1 < line.Length ? line[i + 1] : '\0';

                    if (lineComment)
                    {
                        statement.Append(current);
                        continue;
                    }

                    if (blockComment)
                    {
                        statement.Append(current);
                        if (current == '*' && next == '/')
                        {
                            statement.Append(next);
                            i++;
                            blockComment = false;
                        }
                        continue;
                    }

                    if (quote != '\0')
                    {
                        statement.Append(current);
                        if (current == '\\' && i + 1 < line.Length)
                        {
                            statement.Append(line[++i]);
                        }
                        else if (current == quote)
                        {
                            if (next == quote)
                            {
                                statement.Append(next);
                                i++;
                            }
                            else
                            {
                                quote = '\0';
                            }
                        }
                        continue;
                    }

                    if (current == '-' && next == '-'
                        && (i + 2 >= line.Length || char.IsWhiteSpace(line[i + 2])))
                    {
                        statement.Append(current).Append(next);
                        i++;
                        lineComment = true;
                        continue;
                    }

                    if (current == '#')
                    {
                        statement.Append(current);
                        lineComment = true;
                        continue;
                    }

                    if (current == '/' && next == '*')
                    {
                        statement.Append(current).Append(next);
                        i++;
                        blockComment = true;
                        continue;
                    }

                    if (current == '\'' || current == '"' || current == '`')
                    {
                        quote = current;
                        statement.Append(current);
                        continue;
                    }

                    if (i + delimiter.Length <= line.Length
                        && string.Compare(
                            line,
                            i,
                            delimiter,
                            0,
                            delimiter.Length,
                            StringComparison.Ordinal) == 0)
                    {
                        string completed = statement.ToString();
                        if (HasSqlContent(completed))
                            yield return completed;

                        statement.Length = 0;
                        i += delimiter.Length - 1;
                        continue;
                    }

                    statement.Append(current);
                }

                statement.Append('\n');
                lineComment = false;
            }

            string finalStatement = statement.ToString();
            if (HasSqlContent(finalStatement))
                yield return finalStatement;
        }

        private static bool HasSqlContent(string statement)
        {
            for (int i = 0; i < statement.Length; i++)
            {
                char current = statement[i];
                char next = i + 1 < statement.Length ? statement[i + 1] : '\0';

                if (char.IsWhiteSpace(current))
                    continue;

                if (current == '-' && next == '-'
                    && (i + 2 >= statement.Length || char.IsWhiteSpace(statement[i + 2])))
                {
                    int lineEnd = statement.IndexOf('\n', i + 2);
                    if (lineEnd < 0)
                        return false;

                    i = lineEnd;
                    continue;
                }

                if (current == '#')
                {
                    int lineEnd = statement.IndexOf('\n', i + 1);
                    if (lineEnd < 0)
                        return false;

                    i = lineEnd;
                    continue;
                }

                if (current == '/' && next == '*')
                {
                    int commentEnd = statement.IndexOf("*/", i + 2, StringComparison.Ordinal);
                    if (commentEnd < 0)
                        return false;

                    i = commentEnd + 1;
                    continue;
                }

                return true;
            }

            return false;
        }
    }
}
