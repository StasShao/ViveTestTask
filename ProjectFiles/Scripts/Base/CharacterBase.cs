using ProjectFiles.Scripts.Services;
using UnityEngine;

namespace ProjectFiles.Scripts.Base
{
    public abstract class CharacterBase:MonoBehaviour,ICharacter
    {
        protected abstract void OnTickable();
        protected abstract void Initiate();
        public void Motion()
        {
            OnTickable();
        }

        public void Init()
        {
            Initiate();
        }
    }
}