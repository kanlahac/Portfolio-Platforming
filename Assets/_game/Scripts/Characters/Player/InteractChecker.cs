using System;
using Ui;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Characters.Player
{
    sealed class InteractChecker : MonoBehaviour
    {
        [SerializeField] private DiegeticUi _interactButton;
        [SerializeField] private InputActionReference _interactAction;
        private IInteractable[] _interactables;


        private void OnEnable()
        {
            _interactAction.action.performed += OnInteract;
        }


        private void OnDisable()
        {
            _interactAction.action.performed -= OnInteract;
        }


        private void OnTriggerEnter(Collider other)
        {
            IInteractable[] interactables = other.GetComponents<IInteractable>();

            if (interactables.Length != 0)
            {
                _interactButton.ShowUi();

                _interactables = interactables;
            }
        }


        private void OnTriggerExit(Collider other)
        {
            IInteractable[] interactables = other.GetComponents<IInteractable>();
            
            if (interactables.Length != 0)
            {
                _interactButton.HideUi();

                _interactables = new IInteractable[0];
            }
        }


        private void OnInteract(InputAction.CallbackContext context)
        {
            if (_interactables != null)
            { 
                foreach (IInteractable interactable in _interactables)
                {
                    interactable.Interact();
                }
            }
        }
    }
}
