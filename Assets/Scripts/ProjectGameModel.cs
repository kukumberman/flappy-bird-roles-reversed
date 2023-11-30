using System.Collections.Generic;
using Game.Config;
using Game.Domain;
using Project.Config;
using UnityEngine;

namespace Project
{
    public sealed class ProjectGameModel : GameModel
    {
        public int MaxScore;
        public int Total;
        public bool IsSfxEnabled;
        public bool IsMusicEnabled;
        public float SfxVolume01;
        public float MusicVolume01;
        public bool SkipTutorial;
        public bool TutorialCompleted;
        public bool HasAdblocker;
        public CurrencyWallet Wallet;
        public float Sensitivity01;
        public bool SkinPreviewAutoRotate;
        public string FaceSkin;
        public string HeadSkin;
        public string EyesSkin;
        public List<string> UnlockedSkins = new();
        public string PreferredLanguage;
        public long DailyBonusLastClaimedTimestamp;
        public int DailyBonusRewardIndex;
        public EnergyData FreeRewardEnergyData;

        protected override void PopulateDefaultModel(GameConfig baseConfig)
        {
            if (baseConfig is not ProjectGameConfig config)
            {
                Debug.LogError(
                    $"[{nameof(ProjectGameModel)}] requires [{nameof(GameConfig)}] of type [{nameof(ProjectGameConfig)}]"
                );

                return;
            }

            MaxScore = 0;
            Total = 0;
            IsSfxEnabled = config.GameSettings.Preferences.AudioEnabledByDefault;
            IsMusicEnabled = config.GameSettings.Preferences.AudioEnabledByDefault;
            SfxVolume01 = 0.5f;
            MusicVolume01 = 0.5f;
            SkipTutorial = false;
            TutorialCompleted = false;
            HasAdblocker = false;
            Wallet = new CurrencyWallet();
            Sensitivity01 = 0.5f;
            UnlockedSkins = new List<string>();
        }
    }
}
