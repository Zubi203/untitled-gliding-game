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

    public static class SaveSystem
    {
        private static SaveData saveData = new SaveData();

        [System.Serializable]
        public struct SaveData
        {
            public SettingsData settings;
            public ScoreSaveData score;
            public SeedSaveData seeds;
        }

        public static string SaveFilePath()
        {
            string saveFile = Application.persistentDataPath + "/save_data" + ".fly";
            return saveFile;
        }

        public static void Save()
        {
            HandleSaveData();
        }

        public static void Load()
        {
            HandleLoadData();
        }

        public static void Delete()
        {
            
        }

        public static void HandleSaveData()
        {
            
        }

        public static void HandleLoadData()
        {
            
        }

        #region Async Save

        public static async Task SaveAsynchronously()
        {
            await SaveAsync();
        }

        private static async Task SaveAsync()
        {
            
        }

        #endregion

        #region Async Load

        public static async Task LoadAsynchronously()
        {
            await LoadAsync();
        }

        private static async Task LoadAsync()
        {
            
        }

        #endregion
        
    }
}
