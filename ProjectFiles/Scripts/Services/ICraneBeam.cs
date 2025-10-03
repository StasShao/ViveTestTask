using UnityEngine;

namespace ProjectFiles.Scripts.Services
{
    public interface ICraneBeam:IMech
    {
        Transform CraneBeamTransform { get; }
        Transform CraneTransform { get; }
        Vector3 ForwardEndZonePosition { get; }
        Vector3 BackEndZonePosition { get; }
        Vector3 LeftEndZonePosition { get; }
        Vector3 RightEndZonePosition { get; }
        void OnCraneBeamMove();
        new void Init();
    }
}