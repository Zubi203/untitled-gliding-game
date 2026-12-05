using UnityEngine;

namespace SaveAndLoadSystem
{
    public class SaveDataHandler : Service
    {
        #region Service
            void Awake()
            {
                RegisterToServiceLocator(this);
            }

            void OnDestroy()
            {
                UnregisterFromServiceLocator<SaveDataHandler>();
            }

            #endregion
        
        public ScoreData scoreData;
        public SettingsData settingsData;
        public SeedData seedData;

        void Start()
        {
            scoreData = Resources.Load<ScoreData>(nameof(ScoreData));
            settingsData = Resources.Load<SettingsData>(nameof(SettingsData));
            seedData = Resources.Load<SeedData>(nameof(SeedData));
        }
    }
}
