using UnityEngine;

namespace ProjectFiles.Scripts.Settings.GazAnalizerSettings
{
    [CreateAssetMenu(menuName = "GazAnalizer settings")]
    public class GazAnalizerSettings:ScriptableObject
    {
        [SerializeField] private Material displayMaterial;
        public Material DisplayMaterial { get { return displayMaterial; } }
    }
}