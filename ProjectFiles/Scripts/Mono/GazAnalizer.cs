using System.Collections;
using ProjectFiles.Scripts.Base;
using ProjectFiles.Scripts.Services;
using ProjectFiles.Scripts.Settings.GazAnalizerSettings;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectFiles.Scripts.Mono
{
    public class GazAnalizer:MechBase,IGazAnalizer
    {
        [SerializeField] private GazAnalizerSettings gazAnalizerSettings;
        [SerializeField] private GameObject[] displayObjects;
        [SerializeField] private Slider buttonEnableHud;
        [SerializeField] private Transform zondTransform,dangerZoneTransform;
        [SerializeField] private Text distanceToDangerZoneText;
        public bool IsDisplayEnabled { get;private set; }
        public bool ActivatedTrigger { get;private set; }
        public bool Activate { get;private set; }
        public GazAnalizerSettings GazAnalizerSettings { get; private set; }
        public GameObject[] DisplayObjects { get;private set; }
        public void SetDisplayEnable(bool enabled)
        {
            if (IsDisplayEnabled&&enabled)
            {
                IsDisplayEnabled = false;
                DisableDisplay();
                return;
            }
            Activate = enabled;
        }

        void Tickable()
        {
            distanceToDangerZoneText.text =
                Vector3.Distance(zondTransform.position, dangerZoneTransform.position).ToString();
        }

        private void EnableDisplay()
        {
            IsDisplayEnabled = true;
            foreach (var obj in displayObjects)
            {
                obj.SetActive(true);
            }
            GazAnalizerSettings.DisplayMaterial.EnableKeyword("_EMISSION");
        }

        public void DeactivateButton()
        {
            StopCoroutine(EnableDelay());
            StartCoroutine(ActivateTimer());
        }

        private void DisableDisplay()
        {
            IsDisplayEnabled = false;
            foreach (var obj in displayObjects)
            {
                obj.SetActive(false);
            }
            GazAnalizerSettings.DisplayMaterial.DisableKeyword("_EMISSION");
            buttonEnableHud.gameObject.SetActive(false);
        }

        protected override void Initiate()
        {
            GazAnalizerSettings = gazAnalizerSettings;
            DisplayObjects = displayObjects;
            DisableDisplay();
            StartCoroutine(ActivateTimer());
        }

        protected override void OnTick()
        {
            Tickable();
        }

        private IEnumerator ActivateTimer()
        {
            yield return new WaitUntil(() => Activate);
            if (!ActivatedTrigger&&Activate)
            {
                ActivatedTrigger = true;
                StartCoroutine(EnableDelay());
            }
        }

        private IEnumerator EnableDelay()
        {
            ActivatedTrigger = false;
            buttonEnableHud.gameObject.SetActive(true);
            buttonEnableHud.maxValue = 3.0f;
            buttonEnableHud.value = 0;
            yield return new WaitForSeconds(0.5f);
            buttonEnableHud.value = 0.5f;
            yield return new WaitForSeconds(0.5f);
            buttonEnableHud.value = 1.5f;
            yield return new WaitForSeconds(0.5f);
            buttonEnableHud.value = 2.0f;
            yield return new WaitForSeconds(0.5f);
            buttonEnableHud.value = 2.5f;
            yield return new WaitForSeconds(0.5f);
            buttonEnableHud.value = 3.0f;
            yield return new WaitForSeconds(0.5f);
            if (!Activate)
            {
                buttonEnableHud.value = 0;
                buttonEnableHud.gameObject.SetActive(false);
                yield break;
            }
            buttonEnableHud.value = 0;
            buttonEnableHud.gameObject.SetActive(false);
            EnableDisplay();
        }
    }
}