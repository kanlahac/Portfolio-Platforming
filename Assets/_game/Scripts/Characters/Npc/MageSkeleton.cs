using DG.Tweening;
using UnityEngine;

namespace Characters.Npc
{
    sealed class MageSkeleton : MonoBehaviour
    {
        [SerializeField] private InternalEvent _activateSkeletonsEvent;
        [SerializeField] private InternalEvent _desactivateSkeletonsEvent;
        [SerializeField] private RockLaunch _rockLaunch;
        [SerializeField] private GameObject _vfxSpawn;
        [SerializeField] private ParticleSystem _vfxCasting;
        [SerializeField] private ParticleSystem _vfxLaunch;
        private Animator _animator;
        private bool _isActive;


        private void Awake()
        {
            _animator = GetComponent<Animator>();

            transform.localScale = Vector3.zero;

            _vfxCasting.gameObject.SetActive(false);
            _vfxLaunch.gameObject.SetActive(false);
        }


        private void OnEnable()
        {
            _activateSkeletonsEvent.Event += ActivateSkeleton;
            _desactivateSkeletonsEvent.Event += DesactivateSkeleton;
        }


        private void OnDisable()
        {
            _activateSkeletonsEvent.Event -= ActivateSkeleton;
            _desactivateSkeletonsEvent.Event -= DesactivateSkeleton;
        }


        private void ActivateSkeleton()
        {
            if (_isActive == true) return;

            _isActive = true;

            DOVirtual.DelayedCall(Random.Range(0f, 1f), () =>
            {
                GameObject spawn = Instantiate(_vfxSpawn, transform);
                spawn.SetActive(true);

                _animator.SetTrigger("Spawn");

                transform.localScale = Vector3.one;
            });
        }


        private void DesactivateSkeleton()
        {
            if (_isActive == false) return;

            _isActive = false;

            _animator.SetTrigger("Die");

            DOVirtual.DelayedCall(1.08f, () =>
            {
                transform.localScale = Vector3.zero;
            });
        }


        public void SpawnEnd()
        {
            _animator.SetTrigger("Spellcast");

            _vfxCasting.gameObject.SetActive(true);

            _rockLaunch.Cast();
        }


        public void SpellCastEnd()
        {
            _rockLaunch.Launch(transform.forward, 10f);

            _vfxCasting.gameObject.SetActive(false);
            _vfxLaunch.gameObject.SetActive(true);

            DOVirtual.DelayedCall(1.5f, SpawnEnd);
        }
    }
}
