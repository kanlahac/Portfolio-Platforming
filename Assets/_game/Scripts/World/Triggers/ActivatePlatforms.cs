using DG.Tweening;
using UnityEngine;

namespace World.Triggers
{
    sealed class ActivatePlatforms : MonoBehaviour
    {
        [SerializeField] private GameObject[] _platforms;
        private bool _isActive;


        private void Start()
        {
            foreach (GameObject platform in _platforms)
            {
                platform.transform.localScale = Vector3.zero;
            }
        }


        private void OnTriggerEnter(Collider other)
        {
            if (_isActive == true) return;

            if (other.CompareTag("Player"))
            {
                foreach (GameObject platform in _platforms)
                {
                    platform.transform.DOScale(2f, 0.5f)
                        .SetEase(Ease.OutElastic);

                    _isActive = true;
                }
            }
        }
    }
}