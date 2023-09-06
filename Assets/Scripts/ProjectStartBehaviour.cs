using Game.Enums;
using Project.Enums;
using UnityEngine;

namespace Project
{
    public sealed class ProjectStartBehaviour : MonoBehaviour
    {
        public TextAsset Config;

        public GameConfigScriptableObject ConfigAsScriptableObject;

        public TextAsset LocalizationJsonTextAsset;

        [SerializeField]
        private bool _overrideInitialState;

        public StateType InitialState;

        [SerializeField]
        private bool _overrideHudOrientation;

        public HudOrientation HudOrientation;

        [SerializeField]
        private bool _overrideInputType;

        public InputType InputType;

        public bool OverrideInitialState => Application.isEditor ? _overrideInitialState : false;
        public bool OverrideHudOrientation =>
            Application.isEditor ? _overrideHudOrientation : false;
        public bool OverrideInputType => Application.isEditor ? _overrideInputType : false;
    }
}
