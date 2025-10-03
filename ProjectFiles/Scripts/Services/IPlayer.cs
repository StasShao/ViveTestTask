using ProjectFiles.Scripts.Settings.CharacterSettings;
using UnityEngine;

namespace ProjectFiles.Scripts.Services
{
    public interface IPlayer:ICharacter
    {
        CharacterSettings CharacterSettings { get; }
        CharacterController Controller { get; }
        Transform CameraLookTransform { get; }
    }
}