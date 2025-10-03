using ProjectFiles.Scripts.Base;
using ProjectFiles.Scripts.Core;
using ProjectFiles.Scripts.Services;
using ProjectFiles.Scripts.Settings.GazAnalizerSettings;
using UnityEngine;
using Zenject;

namespace ProjectFiles.Scripts
{
    public class GameManager:MonoBehaviour
    {
        private GameCoreLibrary.InputManager _inputManager;
        private GameCoreLibrary.MechManager _mechManager;
        private GameCoreLibrary.CharacterManager _characterManager;
        [SerializeField] private MechBase[] mechanicks;
        [SerializeField] private CharacterBase[] characters;
        [Inject] private IInputControllable _inputControllable;
        [SerializeField] private GazAnalizerSettings gazAnalizerSettings;
        [SerializeField] private bool displayOn;
        private void Awake()
        {
            _inputManager = new GameCoreLibrary.InputManager(_inputControllable);
            _mechManager = new GameCoreLibrary.MechManager(mechanicks);
            _characterManager = new GameCoreLibrary.CharacterManager(characters);
        }

        private void Update()
        {
            _inputManager.InputTick();
            _mechManager.Tick();
            _characterManager.Tick();
        }

        public void OnHookInputUp(bool hold)
        {
            _inputManager.OnHookUp(hold);
        }
        public void OnHookInputDown(bool hold)
        {
            _inputManager.OnHookDown(hold);
        }
        public void OnHookInputLeft(bool hold)
        {
            _inputManager.OnHookLeft(hold);
        }
        public void OnHookInputRight(bool hold)
        {
            _inputManager.OnHookRight(hold);
        }
        public void OnHookInputBack(bool hold)
        {
            _inputManager.OnHookBack(hold);
        }
        public void OnHookInputForward(bool hold)
        {
            _inputManager.OnHookForward(hold);
        }
    }
}