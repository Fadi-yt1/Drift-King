using System;
using System.IO;
using UnityEngine;
using DriftKing.Core;

namespace DriftKing.Save
{
    /// <summary>
    /// Owns the single source of truth for player state and persists it to a
    /// local JSON file in <see cref="Application.persistentDataPath"/>.
    ///
    /// Writes are atomic (write-temp-then-replace) so a crash mid-save cannot
    /// corrupt the player's progress. All managers read/write through the
    /// <see cref="Data"/> property and call <see cref="Save"/> after a change.
    /// </summary>
    public class SaveManager : MonoSingleton<SaveManager>
    {
        private const string FileName = "driftking_save.json";
        private const string BackupName = "driftking_save.bak";

        private string FilePath => Path.Combine(Application.persistentDataPath, FileName);
        private string BackupPath => Path.Combine(Application.persistentDataPath, BackupName);

        public SaveData Data { get; private set; }

        public event Action OnLoaded;
        public event Action OnSaved;

        protected override void OnSingletonAwake()
        {
            Load();
        }

        public void Load()
        {
            try
            {
                if (File.Exists(FilePath))
                {
                    string json = File.ReadAllText(FilePath);
                    Data = JsonUtility.FromJson<SaveData>(json) ?? new SaveData();
                }
                else if (File.Exists(BackupPath))
                {
                    Debug.LogWarning("[SaveManager] Primary save missing, restoring from backup.");
                    string json = File.ReadAllText(BackupPath);
                    Data = JsonUtility.FromJson<SaveData>(json) ?? new SaveData();
                }
                else
                {
                    Data = new SaveData();
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"[SaveManager] Load failed, starting fresh: {e.Message}");
                Data = new SaveData();
            }

            Migrate();
            OnLoaded?.Invoke();
        }

        /// <summary>Atomic save. Cheap enough to call after any meaningful change.</summary>
        public void Save()
        {
            if (Data == null)
                return;

            try
            {
                string json = JsonUtility.ToJson(Data, prettyPrint: false);
                string tempPath = FilePath + ".tmp";
                File.WriteAllText(tempPath, json);

                if (File.Exists(FilePath))
                    File.Copy(FilePath, BackupPath, overwrite: true);

                if (File.Exists(FilePath))
                    File.Delete(FilePath);
                File.Move(tempPath, FilePath);

                OnSaved?.Invoke();
            }
            catch (Exception e)
            {
                Debug.LogError($"[SaveManager] Save failed: {e.Message}");
            }
        }

        /// <summary>Wipes all progress. Used by Settings "Reset Progress".</summary>
        public void ResetProgress()
        {
            Data = new SaveData();
            Save();
            OnLoaded?.Invoke();
        }

        /// <summary>Applies forward migrations when the schema version changes.</summary>
        private void Migrate()
        {
            // Example pattern for future schema changes:
            // if (Data.schemaVersion < 2) { /* migrate */ Data.schemaVersion = 2; }
            if (Data.schemaVersion < 1)
                Data.schemaVersion = 1;
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused)
                Save();
        }

        protected override void OnApplicationQuit()
        {
            Save();
            base.OnApplicationQuit();
        }
    }
}
