using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;
using Tools;
using UnityEngine.Events;

namespace Characters.Player
{
    [RequireComponent(typeof(CharacterController), typeof(CharacterController))]
    sealed class PlayerJump : MonoBehaviour
    {
        public CharacterData characterData;
        public InputActionReference jumpAction;
        public AudioSource soundJump;
        private CharacterController m_characterController;
        private IPlayerController m_playerController;
        private bool m_isAirborne;


        private void Awake()
        {
            m_characterController = GetComponent<CharacterController>();
            m_playerController = GetComponent<IPlayerController>();
        }


        private void OnEnable()
        {
            jumpAction.action.performed += Jump;
        }


        private void OnDisable()
        {
            jumpAction.action.performed -= Jump;
        }


        private void Update()
        {
            bool isGrounded = m_characterController.isGrounded;

            if (isGrounded)
            {
                if (m_isAirborne)
                {
                    Landed();
                    
                    m_isAirborne = false;
                }
            }
            else
            {
                m_isAirborne = true;
            }
        }


        private void Jump(InputAction.CallbackContext context)
        {
            if (m_characterController.isGrounded == false) return;

            soundJump.Play();

            GamepadTools.Vibrate(0.3f, 0.4f, 0.1f);

            transform.DOScale(Vector3.one * 0.9f, 0.125f)
                .SetLoops(2, LoopType.Yoyo);

            m_playerController.AddForce(Vector3.up, characterData.RuntimeStats.JumpForce);

            m_isAirborne = true;
        }


        private void Landed()
        {
            //onLanded?.Invoke();
        }
    }
}