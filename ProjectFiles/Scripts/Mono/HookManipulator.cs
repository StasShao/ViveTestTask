using ProjectFiles.Scripts.Base;
using ProjectFiles.Scripts.Core;
using ProjectFiles.Scripts.Services;
using UnityEngine;
using Zenject;

namespace ProjectFiles.Scripts.Mono
{
    public class HookManipulator:MechBase,IHook
    {
        protected GameCoreLibrary.MechanicTransformBehaviour MechanicTransformBehaviour;
        [Inject] private IInputControllable _inputControllable;
        [SerializeField] private Transform upEndZoneTransform,bottomEndZoneTransform,hookTransform;
        public Vector3 UpEndZonePosition { get;private set; }
        public Vector3 BottomEndZonePosition { get;private set; }
        public Transform HookTransform { get; private set; }
        private const float HookMoveSpeed = 0.5f;
        public void OnHookMove()
        {
            if (_inputControllable.HookUp)
            {
                MechanicTransformBehaviour.OnMotionPositive(HookMoveSpeed);
            }
            if (_inputControllable.HookDown)
            {
                MechanicTransformBehaviour.OnMotionNegative(HookMoveSpeed);
            }
        }
        protected override void Initiate()
        {
            HookTransform = hookTransform;
            UpEndZonePosition = upEndZoneTransform.localPosition;
            BottomEndZonePosition = bottomEndZoneTransform.localPosition;
            MechanicTransformBehaviour = new GameCoreLibrary.MechanicTransformBehaviour(HookTransform,
                UpEndZonePosition.y,
                BottomEndZonePosition.y,
                GameCoreLibrary.MechanicTransformBehaviour.MovableAxis.Y);
        }
        protected override void OnTick()
        {
            OnHookMove();
        }
    }
}