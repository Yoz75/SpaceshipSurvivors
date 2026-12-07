using UnityEngine;
using UnityEngine.InputSystem;

namespace SpS
{
    public class SelectedInputAssetContainer : MonoBehaviour
    {
        [SerializeField] private InputActionReference VerticalMovementAxisAction_, HorizontalMovementAxisAction_;
        [SerializeField] private InputActionReference RotationAxisAction_;

        public static SelectedInputAssetContainer Instance
        {
            get;
            private set;
        }

        public InputActionReference VerticalMovementAxisAction => VerticalMovementAxisAction_;
        public InputActionReference HorizontalMovementAxisAction => HorizontalMovementAxisAction_;
        public InputActionReference RotationAxisAction => RotationAxisAction_;

        private void Start()
        {
            Instance = this;
        }
    }
}