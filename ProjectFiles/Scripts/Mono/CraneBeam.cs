using ProjectFiles.Scripts.Base;
using ProjectFiles.Scripts.Core;
using ProjectFiles.Scripts.Services;
using UnityEngine;
using Zenject;

namespace ProjectFiles.Scripts.Mono
{
    public class CraneBeam:MechBase,ICraneBeam
    {
        [Inject] private IInputControllable _inputControllable;
        protected GameCoreLibrary.MechanicTransformBehaviour MechanicTransformBehaviourFrontMotion;
        protected GameCoreLibrary.MechanicTransformBehaviour MechanicTransformBehaviourSideMotion;
        [SerializeField] private Transform backEndZoneTransform,forwardEndZoneTransform,leftEndZoneTransform,rightEndZoneTransform,craneBeamTransform,craneTransform;
        public Transform CraneBeamTransform { get; private set; }
        public Transform CraneTransform { get;private set; }
        public Vector3 ForwardEndZonePosition { get;private set; }
        public Vector3 BackEndZonePosition { get;private set; }
        public Vector3 LeftEndZonePosition { get;private set; }
        public Vector3 RightEndZonePosition { get;private set; }
        private const float MoveSpeed = 0.2f;
        public void OnCraneBeamMove()
        {
            if (_inputControllable.HookForward)
            {
                MechanicTransformBehaviourFrontMotion.OnMotionPositive(MoveSpeed);
            }
            if (_inputControllable.HookBack)
            {
                MechanicTransformBehaviourFrontMotion.OnMotionNegative(MoveSpeed);
            }
            if (_inputControllable.HookLeft)
            {
                MechanicTransformBehaviourSideMotion.OnMotionNegative(MoveSpeed);
            }
            if (_inputControllable.HookRight)
            {
                MechanicTransformBehaviourSideMotion.OnMotionPositive(MoveSpeed);
            }
        }

        protected override void Initiate()
        {
            CraneBeamTransform = craneBeamTransform;
            CraneTransform = craneTransform;
            BackEndZonePosition = backEndZoneTransform.localPosition;
            ForwardEndZonePosition = forwardEndZoneTransform.localPosition;
            LeftEndZonePosition = leftEndZoneTransform.localPosition;
            RightEndZonePosition = rightEndZoneTransform.localPosition;
            MechanicTransformBehaviourFrontMotion = new GameCoreLibrary.MechanicTransformBehaviour(CraneBeamTransform,
                ForwardEndZonePosition.z, BackEndZonePosition.z,
                GameCoreLibrary.MechanicTransformBehaviour.MovableAxis.Z);
            MechanicTransformBehaviourSideMotion = new GameCoreLibrary.MechanicTransformBehaviour(CraneTransform,
                RightEndZonePosition.x, LeftEndZonePosition.x,
                GameCoreLibrary.MechanicTransformBehaviour.MovableAxis.X);
        }

        protected override void OnTick()
        {
            OnCraneBeamMove();
        }
    }
}