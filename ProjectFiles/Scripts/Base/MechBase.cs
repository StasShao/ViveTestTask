using ProjectFiles.Scripts.Services;
using UnityEngine;

namespace ProjectFiles.Scripts.Base
{
    public abstract class MechBase:MonoBehaviour,IMech
    {
        protected abstract void Initiate();
        protected abstract void OnTick();
        public void Init()
        {
            Initiate();
        }

        public void Motion()
        {
            OnTick();
        }
    }
}