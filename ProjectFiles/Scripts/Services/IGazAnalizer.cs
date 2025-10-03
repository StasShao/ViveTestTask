using ProjectFiles.Scripts.Settings.GazAnalizerSettings;
using UnityEngine;

namespace ProjectFiles.Scripts.Services
{
    public interface IGazAnalizer:IMech
    {
        bool IsDisplayEnabled { get; }
        bool ActivatedTrigger { get; }
        bool Activate { get; }
        GazAnalizerSettings GazAnalizerSettings { get; }
        GameObject[] DisplayObjects { get; }
        void SetDisplayEnable(bool enabled);
    }
}