namespace ProjectFiles.Scripts.Services
{
    public interface IInputControllable
    {
        public float LookAxisX { get; }
        public float LookAxisY { get; }
        float MoveFrontDirection { get; }
        float MoveSideDirection { get; }
        bool HookUp { get; }
        bool HookDown { get; }
        bool HookForward { get; }
        bool HookRight { get; }
        bool HookLeft { get; }
        bool HookBack { get; }
        void SetHookUp(bool up);
        void SetHookDown(bool down);
        void SetHookForward(bool forward);
        void SetHookRight(bool right);
        void SetHookLeft(bool left);
        void SetHookBack(bool back);
        void SetMoveDirection(float frontDirection,float sideDirection);
        void SetLookAxis(float lookX,float lookY);
    }
}