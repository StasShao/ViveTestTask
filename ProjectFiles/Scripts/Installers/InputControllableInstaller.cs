using ProjectFiles.Scripts.Services;
using Zenject;

namespace ProjectFiles.Scripts.Installers
{
    public class InputControllableInstaller:MonoInstaller,IInputControllable
    {
        public float MoveFrontDirection { get;private set; }
        public float MoveSideDirection { get;private set; }
        public float LookAxisX { get;private set; }
        public float LookAxisY { get;private set; }
        public bool HookUp { get; private set; }
        public bool HookDown { get;private set; }
        public bool HookForward { get;private set; }
        public bool HookRight { get;private set; }
        public bool HookLeft { get;private set; }
        public bool HookBack { get;private set; }
        public void SetHookUp(bool up)
        {
            HookUp = up;
        }

        public void SetHookDown(bool down)
        {
            HookDown = down;
        }

        public void SetHookForward(bool forward)
        {
            HookForward = forward;
        }

        public void SetHookRight(bool right)
        {
            HookRight = right;
        }

        public void SetHookLeft(bool left)
        {
            HookLeft = left;
        }

        public void SetHookBack(bool back)
        {
            HookBack = back;
        }

        public void SetMoveDirection(float frontDirection, float sideDirection)
        {
            MoveFrontDirection = frontDirection;
            MoveSideDirection = sideDirection;
        }

        public void SetLookAxis(float lookX, float lookY)
        {
            LookAxisX = lookX;
            LookAxisY = lookY;
        }

        public override void InstallBindings()
        {
            Container.Bind<IInputControllable>().To<InputControllableInstaller>().FromComponentInNewPrefab(this)
                .AsSingle();
        }
    }
}