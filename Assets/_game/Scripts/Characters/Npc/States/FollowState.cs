using DG.Tweening;
using TMPro;
using Ui;
using UnityEngine;
using UnityEngine.AI;

namespace Characters.Npc.States
{
    public class FollowState : MonoBehaviour, IEnemyState
    {
        [field: SerializeField] public EnemyStates StateName { get; set; }

        [SerializeField] private Animator _animator;
        [SerializeField] private Transform _player;
        [SerializeField] private NavMeshAgent _agent;
        [SerializeField] private TextMeshProUGUI _questText;
        [SerializeField] private LevelData _levelData;


        private bool _isActive;
        private float _distance;
        private bool _canJump = true;


        public void StartState()
        {
            DOVirtual.DelayedCall(3.2f, () =>
            {
                _isActive = true;
            });

            _animator.SetBool("Awaken", true);
            _agent.ResetPath();

            _questText.text = "Bring the Viking warrior home";
            
            _levelData.SetLevelQuest();
        }


        public void StopState()
        {
            _isActive = false;
        }


        private void Update()
        {
            if (_isActive == false) return;

            _distance = Vector3.Distance(_agent.transform.position, _player.position);

            if (_distance < _agent.stoppingDistance)
            {
                _agent.isStopped = true;

                _animator.SetBool("IdleWalk", false);
            }
            else
            {
                _agent.isStopped = false;

                _animator.SetBool("IdleWalk", true);

                _agent.destination = _player.transform.position;
            }

            if (_agent.isOnOffMeshLink == true)
            {
                Jump();
            }
        }


        private void Jump()
        {
            if (_canJump == false) return;

            _canJump = false;

            _animator.SetBool("Jump", true);

            transform.DOKill();
            transform.DOJump(
                endValue: _agent.currentOffMeshLinkData.endPos,
                jumpPower: 4f,
                numJumps: 1,
                duration: 1.0f
            )
            .SetEase(Ease.Linear)
            .OnComplete(() =>
            {
                _agent.CompleteOffMeshLink();
                _animator.SetBool("Jump", false);

                _canJump = true;
            });
        }

    }
}
