using UnityEngine;

namespace ProjectFiles.Scripts.Services
{
    public interface IHook:IMech
    {
        Vector3 UpEndZonePosition { get; }
        Vector3 BottomEndZonePosition { get; }
        Transform HookTransform { get; }
        void OnHookMove();
        new void Init();
    }
}