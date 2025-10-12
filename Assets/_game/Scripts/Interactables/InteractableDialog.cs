using TMPro;
using Tools;
using Ui;
using UnityEngine;

namespace Interactables
{
    sealed class InteractableDialog : MonoBehaviour, IInteractable
    {
        [SerializeField] private DiegeticUi _dialog;
        [SerializeField] private TextMeshProUGUI _dialogText;
        [SerializeField] private DialogData _dialogData;
        [SerializeField] private float _dialogDuration;
        [SerializeField] private AudioSource _soundDialog;
        private Animator _animator;
        private bool _cheerTriggerExist;


        private void Awake()
        {
            _animator = GetComponent<Animator>();
            _cheerTriggerExist = CheckParameter("Cheer", AnimatorControllerParameterType.Trigger);
        }


        public void Interact()
        {
            if (_dialog.IsActive) return;

            string text = _dialogData.DialogList[Random.Range(0, _dialogData.DialogList.Length)];
            _dialogText.text = text;

            _soundDialog.Play();

            if (_cheerTriggerExist == true) _animator.SetTrigger("Cheer");

            _dialog.ShowUi(_dialogDuration);

            GamepadTools.Vibrate(0.5f, 0.5f, 0.1f);
        }


        private bool CheckParameter(string parameterName, AnimatorControllerParameterType type)
        {
            if (_animator == null) return false;

            foreach (AnimatorControllerParameter parameter in _animator.parameters)
            {
                if (parameter.name == parameterName && parameter.type == type)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
