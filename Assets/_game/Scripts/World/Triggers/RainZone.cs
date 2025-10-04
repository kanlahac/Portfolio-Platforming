using DG.Tweening;
using UnityEngine;

namespace World.Triggers
{
    sealed class RainZone : MonoBehaviour
    {
        [SerializeField] private Light _directionalLight;
        private Material _skyboxMaterial;
        private Color _initialColor;


        private void Start()
        {
            _initialColor = _directionalLight.color;

            Material original = RenderSettings.skybox;
            _skyboxMaterial = new Material(original);
            RenderSettings.skybox = _skyboxMaterial;
        }


        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player") == false) return;

            _directionalLight.DOColor(Color.gray, 2.5f)
                .SetEase(Ease.InOutSine);

            _skyboxMaterial.DOFloat(1f, "_FogIntensity", 2.5f)
                .SetEase(Ease.InOutSine);

            _skyboxMaterial.DOFloat(0.75f, "_FogFill", 2.5f)
                .SetEase(Ease.InOutSine);
        }


        private void OnTriggerExit(Collider other)
        {
            if (other.CompareTag("Player") == false) return;

            _directionalLight.DOColor(_initialColor, 2.5f)
                .SetEase(Ease.InOutSine);

            _skyboxMaterial.DOFloat(0f, "_FogIntensity", 2.5f)
                .SetEase(Ease.InOutSine);

            _skyboxMaterial.DOFloat(0f, "_FogFill", 2.5f)
                .SetEase(Ease.InOutSine);
        }
    }
}