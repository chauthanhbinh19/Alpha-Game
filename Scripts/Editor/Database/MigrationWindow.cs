using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using MySqlConnector;

namespace Game.Editor.Database
{
    internal sealed class MigrationWindow : EditorWindow
    {
        private List<MigrationFile> _migrations = new List<MigrationFile>();
        private List<SeederFile> _seeders = new List<SeederFile>();
        private readonly HashSet<string> _completedMigrationsThisRun =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private readonly HashSet<string> _completedSeedersThisRun =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private string _status;
        private MessageType _statusType = MessageType.Info;
        private Vector2 _scrollPosition;
        private static readonly Color SuccessColor = new Color(0.35f, 0.8f, 0.4f);

        [MenuItem("Tools/Database/Migrations")]
        private static void Open()
        {
            GetWindow<MigrationWindow>("Database Migrations");
        }

        private void OnEnable()
        {
            RefreshMigrations();
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("Database migrations", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "Only non-empty SQL files are executed. Empty migration files remain pending.",
                MessageType.Info);
            EditorGUILayout.HelpBox(
                "Run seeders only after the database schema migrations have been applied.",
                MessageType.Warning);

            if (GUILayout.Button("Test database connection"))
                TestConnection();

            if (GUILayout.Button("Refresh"))
                RefreshMigrations();

            _scrollPosition = EditorGUILayout.BeginScrollView(_scrollPosition);
            foreach (MigrationFile migration in _migrations)
            {
                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.LabelField(migration.Name);
                if (_completedMigrationsThisRun.Contains(migration.Name))
                {
                    Color previousColor = GUI.color;
                    GUI.color = SuccessColor;
                    EditorGUILayout.LabelField("Completed", GUILayout.Width(110));
                    GUI.color = previousColor;
                }
                else
                {
                    EditorGUILayout.LabelField(
                        migration.IsEmpty ? "Empty - skipped" : "SQL",
                        GUILayout.Width(110));
                }
                EditorGUILayout.EndHorizontal();
            }

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Seeders", EditorStyles.boldLabel);
            foreach (SeederFile seeder in _seeders)
            {
                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.LabelField(seeder.Name);
                if (_completedSeedersThisRun.Contains(seeder.Name))
                {
                    Color previousColor = GUI.color;
                    GUI.color = SuccessColor;
                    EditorGUILayout.LabelField("Completed", GUILayout.Width(110));
                    GUI.color = previousColor;
                }
                else
                {
                    EditorGUILayout.LabelField(
                        seeder.IsEmpty ? "Empty - skipped" : "SQL",
                        GUILayout.Width(110));
                }
                EditorGUILayout.EndHorizontal();
            }
            EditorGUILayout.EndScrollView();

            EditorGUILayout.BeginHorizontal();
            Color previousBackgroundColor = GUI.backgroundColor;
            GUI.backgroundColor = new Color(0.22f, 0.56f, 0.32f);
            if (GUILayout.Button("Run Migrate", GUILayout.Height(30)))
                ApplyMigrations();

            GUI.backgroundColor = new Color(0.2f, 0.42f, 0.68f);
            if (GUILayout.Button("Run Seeder", GUILayout.Height(30)))
                ApplySeeders();
            GUI.backgroundColor = previousBackgroundColor;
            EditorGUILayout.EndHorizontal();

            if (!string.IsNullOrWhiteSpace(_status))
            {
                Color previousColor = GUI.color;
                GUI.color = _statusType == MessageType.Error ? new Color(1f, 0.55f, 0.55f) : SuccessColor;
                EditorGUILayout.HelpBox(_status, _statusType);
                GUI.color = previousColor;
            }
        }

        private void TestConnection()
        {
            try
            {
                using (var connection = new MySqlConnection(DatabaseConfig.ConnectionString))
                {
                    connection.Open();
                    _status = "Connection successful.";
                    _statusType = MessageType.Info;
                }
            }
            catch (Exception exception)
            {
                _status = "Connection failed: " + exception.Message;
                _statusType = MessageType.Error;
                Debug.LogException(exception);
            }
        }

        private void RefreshMigrations()
        {
            try
            {
                _migrations = MigrationRunner.ReadMigrations();
                _seeders = SeederRunner.ReadSeeders();
                _status = "Loaded " + _migrations.Count + " migration file(s) and "
                    + _seeders.Count + " seeder file(s).";
                _statusType = MessageType.Info;
            }
            catch (Exception exception)
            {
                _status = exception.Message;
                _statusType = MessageType.Error;
                Debug.LogException(exception);
            }
        }

        private void ApplyMigrations()
        {
            if (!EditorUtility.DisplayDialog(
                    "Apply database migrations",
                    "This applies pending SQL files to the configured database. The initial schema migration drops and recreates its tables, permanently deleting their existing data. Continue?",
                    "Apply",
                    "Cancel"))
            {
                return;
            }

            try
            {
                _completedMigrationsThisRun.Clear();
                List<string> applied = MigrationRunner.ApplyPendingMigrations(
                    migrationName => _completedMigrationsThisRun.Add(migrationName));
                _migrations = MigrationRunner.ReadMigrations();
                _status = applied.Count == 0
                    ? "Run Migrate completed. No pending migration files."
                    : "Run Migrate completed. " + applied.Count + " file(s) applied.";
                _statusType = MessageType.Info;
            }
            catch (Exception exception)
            {
                _status = "Run Migrate stopped. " + exception.Message
                    + " Completed before failure: " + _completedMigrationsThisRun.Count + " file(s).";
                _statusType = MessageType.Error;
                Debug.LogException(exception);
            }
        }

        private void ApplySeeders()
        {
            if (!EditorUtility.DisplayDialog(
                    "Run database seeders",
                    "This inserts initial roles, permissions, and static game data into the configured database. The schema migrations must already be applied. Continue?",
                    "Run",
                    "Cancel"))
            {
                return;
            }

            try
            {
                _completedSeedersThisRun.Clear();
                List<string> applied = SeederRunner.ApplyPendingSeeders(
                    (seederName, phase, progress) =>
                    {
                        string progressText = phase + ": " + seederName + " ("
                            + Mathf.RoundToInt(progress * 100f) + "%)";
                        EditorUtility.DisplayProgressBar(
                            "Run Seeder",
                            progressText,
                            Mathf.Clamp01(progress));
                    },
                    seederName => _completedSeedersThisRun.Add(seederName));
                _seeders = SeederRunner.ReadSeeders();
                _status = applied.Count == 0
                    ? "Run Seeder completed. No pending seeder files."
                    : "Run Seeder completed. " + applied.Count + " file(s) applied.";
                _statusType = MessageType.Info;
            }
            catch (Exception exception)
            {
                _status = "Run Seeder stopped. " + exception.Message
                    + " Completed before failure: " + _completedSeedersThisRun.Count
                    + " file(s). For resumable files, rerun without editing the SQL file to "
                    + "continue from the last saved batch.";
                _statusType = MessageType.Error;
                Debug.LogException(exception);
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }
        }
    }
}
