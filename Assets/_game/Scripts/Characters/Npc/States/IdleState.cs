using UnityEngine;
using UnityEngine.AI;

namespace Characters.Npc.States
{
    sealed class IdleState : MonoBehaviour, IEnemyState
    {
        [field: SerializeField] public EnemyStates StateName { get; set; }

        [SerializeField] private Animator _animator;
        [SerializeField] private Transform _model;
        [SerializeField] private NavMeshAgent _agent;

        private Vector3 _initialPosition;
        private bool _isActive;


        private void Awake()
        {
            _initialPosition = transform.position;
        }


        public void StartState()
        {
            _isActive = true;

            _agent.SetDestination(_initialPosition);
        }


        public void StopState()
        {
            _isActive = false;

            _animator.SetBool("IdleWalk", false);
        }


        private void Update()
        {
            if (_isActive == false) return;
    
            if (_agent.remainingDistance > _agent.stoppingDistance)
            {
                _animator.SetBool("IdleWalk", true);
            }
            else
            {
                Quaternion lookTarget = Quaternion.LookRotation(Vector3.back);

                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    lookTarget,
                    5f * Time.deltaTime
                );

                _animator.SetBool("IdleWalk", false);
                _animator.SetBool("Awaken", false);

                _agent.ResetPath();
            }
        }
    }
}
