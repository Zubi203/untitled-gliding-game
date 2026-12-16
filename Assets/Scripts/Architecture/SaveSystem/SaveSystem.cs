using UnityEngine;
using System.IO;
using System.Threading.Tasks;

namespace SaveAndLoadSystem
{
    public interface ISaveable<T>
    {
        void Save(ref T data);
        void Load(T data);
    }

    [System.Serializable]
    public struct SaveData
    {
        public Settings settings;
        public ScoreSaveData score;
        public SeedSaveData seeds;
    }

    public static class SaveSystem
    {
        private static SaveData saveData = new SaveData();

        public static string SaveFilePath()
        {
            string fileName = "/save_data";
            string fileExtention = ".monke";
            string saveFile = Application.persistentDataPath + fileName + fileExtention;
            return saveFile;
        }

        public static void Save()
        {
            HandleSaveData();

            string json = JsonUtility.ToJson(saveData, true);
            string encryptedText = EncryptionUtility.EncryptString(json);
            File.WriteAllText(SaveFilePath(), encryptedText);
        }

        public static void Load()
        {
            if (!File.Exists(SaveFilePath())) return;

            string encryptedContent = File.ReadAllText(SaveFilePath());
            string savedContent = EncryptionUtility.DecryptString(encryptedContent);
            saveData = JsonUtility.FromJson<SaveData>(savedContent);

            HandleLoadData();
        }

        public static void Delete()
        {
            if (File.Exists(SaveFilePath()))
            {
                File.Delete(SaveFilePath());
            }
        }

        private static void HandleSaveData()
        {
            SaveDataHandler dataHandler;
            if (!ServiceLocator.Instance.TryGetService<SaveDataHandler>(out dataHandler)) return;

            dataHandler.scoreData.Save(ref saveData.score);
            dataHandler.settingsData.Save(ref saveData.settings);
            dataHandler.seedData.Save(ref saveData.seeds);
        }

        private  static void HandleLoadData()
        {
            SaveDataHandler dataHandler;
            if (!ServiceLocator.Instance.TryGetService<SaveDataHandler>(out dataHandler)) return;

            dataHandler.scoreData.Load(saveData.score);
            dataHandler.settingsData.Load(saveData.settings);
            dataHandler.seedData.Load(saveData.seeds);
        }

        #region Async Save

        public static async Task SaveAsynchronously()
        {
            await SaveAsync();
        }

        private static async Task SaveAsync()
        {
            HandleSaveData();

            string json = JsonUtility.ToJson(saveData, true);
            string encryptedText = EncryptionUtility.EncryptString(json);
            await File.WriteAllTextAsync(SaveFilePath(), encryptedText);
        }

        #endregion

        #region Async Load

        public static async Task LoadAsynchronously()
        {
            await LoadAsync();
        }

        private static async Task LoadAsync()
        {
            string encryptedContent = await File.ReadAllTextAsync(SaveFilePath());
            string savedContent = EncryptionUtility.DecryptString(encryptedContent);
            saveData = JsonUtility.FromJson<SaveData>(savedContent);

            HandleLoadData();
        }

        #endregion
        
    }
}
