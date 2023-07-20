using Game.Enums;
using Project.Enums;
using UnityEngine;

namespace Project
{
    public sealed class ProjectStartBehaviour : MonoBehaviour
    {
        [SerializeField]
        public TextAsset Config;

        [SerializeField]
        public GameConfigScriptableObject ConfigAsScriptableObject;

        [SerializeField]
        public bool OverrideInitialState;

        [SerializeField]
        public StateType InitialState;

        [SerializeField]
        public bool OverrideHudOrientation;

        [SerializeField]
        public HudOrientation HudOrientation;

        [SerializeField]
        public bool OverrideInputType;

        [SerializeField]
        public InputType InputType;
    }
}
