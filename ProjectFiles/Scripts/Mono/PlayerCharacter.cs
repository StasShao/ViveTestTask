using ProjectFiles.Scripts.Base;
using ProjectFiles.Scripts.Core;
using ProjectFiles.Scripts.Services;
using ProjectFiles.Scripts.Settings.CharacterSettings;
using UnityEngine;
using Zenject;

namespace ProjectFiles.Scripts.Mono
{
    public class PlayerCharacter:CharacterBase,IPlayer
    {
        [SerializeField] private CharacterController characterController;
        [SerializeField] private Transform cameraLookTransform;
        [SerializeField] private CharacterSettings characterSettings;
        [Inject] private IInputControllable _inputControllable;
        protected GameCoreLibrary.PlayerBehaviour PlayerBehaviour;
        private const float MoveSpeed = 0.02f;
        public CharacterSettings CharacterSettings { get;private set; }
        public CharacterController Controller { get; private set; }
        public Transform CameraLookTransform { get; private set; }
        protected override void OnTickable()
        {
            PlayerBehaviour.OnTick();
        }
        protected override void Initiate()
        {
            Controller = characterController;
            CameraLookTransform = cameraLookTransform;
            CharacterSettings = characterSettings;
            PlayerBehaviour = new GameCoreLibrary.PlayerBehaviour(this,_inputControllable);
        }
    }
}