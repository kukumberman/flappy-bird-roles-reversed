using Game.Config;
using Game.Domain;
using Project.Config;
using UnityEngine;

namespace Project
{
    public sealed class ProjectGameModel : GameModel
    {
        public int MaxScore;
        public bool IsAudioEnabled;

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
            IsAudioEnabled = config.GameSettings.AudioEnabledByDefault;
        }
    }
}
