using UnityEngine;

namespace ProjectFiles.Scripts.Settings.CharacterSettings
{
    [CreateAssetMenu(menuName = "Character settings")]
    public class CharacterSettings:ScriptableObject
    {
        [SerializeField] private float characterMoveSpeed, characterLookSpeed,gravity;
        public float CharacterMoveSpeed { get { return characterMoveSpeed; } }
        public float CharacterLookSpeed { get { return characterLookSpeed; } }
        public float Gravity { get { return gravity; } }
    }
}