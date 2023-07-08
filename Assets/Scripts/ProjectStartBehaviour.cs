using Project.Enums;
using UnityEngine;

namespace Project
{
    public sealed class ProjectStartBehaviour : MonoBehaviour
    {
        [SerializeField]
        public TextAsset Config;

        [SerializeField]
        public bool OverrideInitialState;

        [SerializeField]
        public StateType InitialState;
    }
}
