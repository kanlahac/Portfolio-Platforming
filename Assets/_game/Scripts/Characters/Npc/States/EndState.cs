using UnityEngine;
using UnityEngine.AI;

namespace Characters.Npc.States
{
    sealed class EndState : MonoBehaviour, IEnemyState
    {
        [field: SerializeField] public EnemyStates StateName { get; set; }

        [SerializeField] private Animator _animator;
        [SerializeField] private NavMeshAgent _agent;


        public void StartState()
        {
            _agent.ResetPath();
            _animator.SetTrigger("Taunt");
        }


        public void StopState(){}
    }
}
