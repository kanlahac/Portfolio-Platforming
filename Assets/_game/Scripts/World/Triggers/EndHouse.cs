using UnityEngine;
using Characters.Npc.States;
using Ui;

namespace World.Triggers
{
    sealed class EndHouse : MonoBehaviour
    {
        [SerializeField] private End _endUi;


        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Enemy"))
            {
                StateMachine stateMachine = other.GetComponent<StateMachine>();
                stateMachine.ChangeState(EnemyStates.End);

                _endUi.ShowEnd();
            }
        }
    }
}
