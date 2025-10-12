using DG.Tweening;
using UnityEngine;

namespace Characters.Player
{
    [RequireComponent(typeof (CharacterController))]
    sealed class ResetPosition : MonoBehaviour
    {
        [SerializeField] private LevelData _levelData;
        [SerializeField] CharacterData _characterData;
        [SerializeField] float _deathHeight;
        [SerializeField] private GameObject _model;
        [SerializeField] private ParticleSystem _vfxSkull;
        [SerializeField] private AudioSource _soundReset;
        private CharacterController _characterController;
        private bool _canReset = true;


        private void Awake()
        {
            _characterController = GetComponent<CharacterController>();
        }


        private void Update()
        {
            if (transform.position.y < _deathHeight)
            {
                _characterController.enabled = false;

                _vfxSkull.Play();
                _soundReset.Play();
                _model.SetActive(false);

                if (_canReset == false) return;

                _canReset = false;

                DOVirtual.DelayedCall(1.25f, () =>
                {
                    _model.SetActive(true);
                    _levelData.AddDead();

                    transform.position = _characterData.ResetPosition;
                    _characterController.enabled = true;
                    _canReset = true;
                });
            }
        }
    }
}
