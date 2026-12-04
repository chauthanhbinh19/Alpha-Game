using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Game.Editor.Database
{
    internal sealed class MigrationWindow : EditorWindow
    {
        private List<MigrationFile> _migrations = new List<MigrationFile>();
        private List<SeederFile> _seeders = new List<SeederFile>();
        private string _status;
        private MessageType _statusType = MessageType.Info;
        private Vector2 _scrollPosition;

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

            if (GUILayout.Button("Refresh"))
                RefreshMigrations();

            _scrollPosition = EditorGUILayout.BeginScrollView(_scrollPosition);
            foreach (MigrationFile migration in _migrations)
            {
                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.LabelField(migration.Name);
                EditorGUILayout.LabelField(
                    migration.IsEmpty ? "Empty - skipped" : "SQL",
                    GUILayout.Width(110));
                EditorGUILayout.EndHorizontal();
            }

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Seeders", EditorStyles.boldLabel);
            foreach (SeederFile seeder in _seeders)
            {
                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.LabelField(seeder.Name);
                EditorGUILayout.LabelField(
                    seeder.IsEmpty ? "Empty - skipped" : "SQL",
                    GUILayout.Width(110));
                EditorGUILayout.EndHorizontal();
            }
            EditorGUILayout.EndScrollView();

            if (GUILayout.Button("Apply non-empty pending migrations"))
                ApplyMigrations();

            if (GUILayout.Button("Run non-empty pending seeders"))
                ApplySeeders();

            if (!string.IsNullOrWhiteSpace(_status))
                EditorGUILayout.HelpBox(_status, _statusType);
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
                List<string> applied = MigrationRunner.ApplyPendingMigrations();
                _migrations = MigrationRunner.ReadMigrations();
                _status = applied.Count == 0
                    ? "No non-empty pending migrations."
                    : "Applied: " + string.Join(", ", applied);
                _statusType = MessageType.Info;
            }
            catch (Exception exception)
            {
                _status = exception.Message;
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
                List<string> applied = SeederRunner.ApplyPendingSeeders();
                _seeders = SeederRunner.ReadSeeders();
                _status = applied.Count == 0
                    ? "No non-empty pending seeders."
                    : "Applied: " + string.Join(", ", applied);
                _statusType = MessageType.Info;
            }
            catch (Exception exception)
            {
                _status = exception.Message;
                _statusType = MessageType.Error;
                Debug.LogException(exception);
            }
        }
    }
}
