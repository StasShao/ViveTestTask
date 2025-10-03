using System;
using ProjectFiles.Scripts.Services;
using UnityEngine;

namespace ProjectFiles.Scripts.Core
{
    public abstract class GameCoreLibrary
    {
        #region Input
        public class InputManager
        {
            private readonly IInputControllable _inputControllable;

            public InputManager(IInputControllable inputControllable)
            {
                _inputControllable = inputControllable;
            }

            public void OnHookUp(bool hold)
            {
                _inputControllable.SetHookUp(hold);
            }
            public void OnHookDown(bool hold)
            {
                _inputControllable.SetHookDown(hold);
            }
            public void OnHookForward(bool hold)
            {
                _inputControllable.SetHookForward(hold);
            }
            public void OnHookBack(bool hold)
            {
                _inputControllable.SetHookBack(hold);
            }
            public void OnHookLeft(bool hold)
            {
                _inputControllable.SetHookLeft(hold);
            }
            public void OnHookRight(bool hold)
            {
                _inputControllable.SetHookRight(hold);
            }

            public void InputTick()
            {
                OnPcInput();
            }

            private void OnPcInput()
            {
                _inputControllable.SetMoveDirection(Input.GetAxis("Vertical"),Input.GetAxis("Horizontal"));
                _inputControllable.SetLookAxis(Input.GetAxis("Mouse X"),Input.GetAxis("Mouse Y"));
            }
        }
        #endregion
        
        #region Mechanicks
        public class MechManager
        {
            private readonly IMech[] _meches;

            public MechManager(IMech[] meches)
            {
                _meches = meches;
                Init();
            }

            public void Init()
            {
                foreach (var mech in _meches)
                {
                    mech.Init();
                }
            }
            public void Tick()
            {
                foreach (var mech in _meches)
                {
                    mech.Motion();
                }
            }
        }
        public class MechanicTransformBehaviour
        {
            private Transform _transform;
            private float _maxClamp;
            private float _minClamp;
            private MovableAxis _movableAxisChose;
            public MechanicTransformBehaviour(Transform movableTransform,float maxClamp,float minClamp,MovableAxis axis)
            {
                _transform = movableTransform;
                _maxClamp = maxClamp;
                _minClamp = minClamp;
                _movableAxisChose = axis;
            }
            public void OnMotionNegative(float moveSpeed)
            {
                var localPos = _transform.localPosition;
                var posX = localPos.x;
                var posY = localPos.y;
                var posZ = localPos.z;
                if (_movableAxisChose == MovableAxis.X)
                {
                    posX = Mathf.Clamp(posX - moveSpeed * Time.deltaTime, _minClamp, _maxClamp);
                }
                if (_movableAxisChose == MovableAxis.Y)
                {
                    posY = Mathf.Clamp(posY - moveSpeed * Time.deltaTime, _minClamp, _maxClamp);
                }
                if (_movableAxisChose == MovableAxis.Z)
                {
                    posZ = Mathf.Clamp(posZ - moveSpeed * Time.deltaTime, _minClamp, _maxClamp);
                    
                }
                _transform.localPosition = new Vector3(posX, posY,posZ);
            }
            public void OnMotionPositive(float moveSpeed)
            {
                var localPos = _transform.localPosition;
                var posX = localPos.x;
                var posY = localPos.y;
                var posZ = localPos.z;
                if (_movableAxisChose == MovableAxis.X)
                {
                    posX = Mathf.Clamp(posX + moveSpeed * Time.deltaTime, _minClamp, _maxClamp);
                }
                if (_movableAxisChose == MovableAxis.Y)
                {
                    posY = Mathf.Clamp(posY + moveSpeed * Time.deltaTime, _minClamp, _maxClamp);
                }
                if (_movableAxisChose == MovableAxis.Z)
                {
                    posZ = Mathf.Clamp(posZ + moveSpeed * Time.deltaTime, _minClamp, _maxClamp);
                    
                }
                _transform.localPosition = new Vector3(posX, posY,posZ);
            }

            public enum MovableAxis
            {
                X,Y,Z
            }
            
        }
        
        #endregion
        
        #region Character
        public class CharacterManager
        {
            private readonly ICharacter[] _characters;

            public CharacterManager(ICharacter[] characters)
            {
                _characters = characters;
                Init();
            }

            public void Init()
            {
                foreach (var character in _characters)
                {
                    character.Init();
                }
            }
            public void Tick()
            {
                foreach (var character in _characters)
                {
                    character.Motion();
                }
            }
        }
        public class PlayerBehaviour
        {
            private readonly IPlayer _player;
            private readonly IInputControllable _inputControllable;

            public PlayerBehaviour(IPlayer player,IInputControllable inputControllable)
            {
                _player = player;
                _inputControllable = inputControllable;
            }
            public void OnTick()
            {
                var controller = _player.Controller;
                var cameraLookTransform = _player.CameraLookTransform;
                controller.Move(controller.transform.forward * _player.CharacterSettings.CharacterMoveSpeed * _inputControllable.MoveFrontDirection);
                controller.Move(controller.transform.right * _player.CharacterSettings.CharacterMoveSpeed * _inputControllable.MoveSideDirection);
                controller.transform.Rotate(0,_inputControllable.LookAxisX * _player.CharacterSettings.CharacterLookSpeed,0);
                cameraLookTransform.Rotate(-_inputControllable.LookAxisY * _player.CharacterSettings.CharacterLookSpeed,0,0);
                if (!controller.isGrounded)
                {
                    controller.Move(-controller.transform.up * _player.CharacterSettings.Gravity);
                }
            }
        }
        #endregion
    }
}
