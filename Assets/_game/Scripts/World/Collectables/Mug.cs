using DG.Tweening;
using Tools;
using UnityEngine;

namespace World.Collectables
{
    sealed class Mug : MonoBehaviour
    {
        [SerializeField] private LevelData _levelData;
        [SerializeField] private ParticleSystem _vfxTaked;
        [SerializeField] private AudioSource _soundCollected;
        private Collider _collider;


        private void Awake()
        {
            _collider = GetComponent<Collider>();
        }


        private void Start()
        {
            transform.DOLocalRotate(Vector3.up * -360, Random.Range(2f, 3f), RotateMode.LocalAxisAdd)
                .SetEase(Ease.Linear)
                .SetLoops(-1);
        }


        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                _levelData.AddMug();
                
                _vfxTaked.Play();
                _soundCollected.Play();

                _collider.enabled = false;

                GamepadTools.Vibrate(0.75f, 0.75f, 0.1f);

                transform.DOScale(0f, 0.5f)
                    .SetEase(Ease.OutExpo)
                    .OnComplete(() =>
                    {
                        transform.DOKill();
                        Destroy(gameObject);
                    });
            }
        }
    }
}
