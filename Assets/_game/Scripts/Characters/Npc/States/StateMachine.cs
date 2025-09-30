using System.Collections.Generic;
using UnityEngine;

namespace Characters.Npc.States
{
    sealed class StateMachine : MonoBehaviour,IInteractable
    {
        [HideInInspector] public EnemyStates CurrentState;
        private Dictionary<EnemyStates, IEnemyState> _statesDictionary = new Dictionary<EnemyStates, IEnemyState>();


        private void Awake()
        {
            IEnemyState[] states = GetComponents<IEnemyState>();

            foreach (IEnemyState state in states)
            {
                _statesDictionary.Add(
                    state.StateName,
                    state
                );
            }
        }


        private void Start()
        {
            ChangeState(EnemyStates.Idle);
        }


        public void Interact()
        {
            ChangeState(EnemyStates.Follow);
        }


        public void ChangeState(EnemyStates newState)
        {
            foreach (KeyValuePair<EnemyStates, IEnemyState> state in _statesDictionary)
            {
                state.Value.StopState();
            }

            _statesDictionary[newState].StartState();
            CurrentState = newState;
        }
    }
}
