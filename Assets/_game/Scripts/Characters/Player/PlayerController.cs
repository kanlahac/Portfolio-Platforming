using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace Characters.Player
{
    [RequireComponent(typeof(CharacterController))]
    sealed class PlayerController : MonoBehaviour, IPlayerController
    {
        [Header("References")]
        public InputActionReference moveAction;
        public CharacterData characterData;
        public Transform model;
        public Animator animator;

        private Vector3 m_externalForces;
        private CharacterController m_characterController;
        private float m_gravitySpeed;


        private void OnEnable()
        {
            moveAction.action.Enable();
        }


        private void OnDisable()
        {
            moveAction.action.Disable();
        }


        private void Awake()
        {
            m_characterController = GetComponent<CharacterController>();
        }


        private void Update()
        {
            if (m_characterController.enabled == false) return;

            Vector2 moveInput = moveAction.action.ReadValue<Vector2>();
            Vector3 move = new Vector3(
                moveInput.x,
                0f,
                moveInput.y
            );

            if (move != Vector3.zero)
            {
                Quaternion lookTarget = Quaternion.LookRotation(move);

                model.rotation = Quaternion.Slerp(
                    model.rotation,
                    lookTarget,
                    15f * Time.deltaTime
                );  
            }

            m_gravitySpeed += characterData.RuntimeStats.GravityForce * Time.deltaTime;

            if (m_characterController.isGrounded && m_gravitySpeed < 0) m_gravitySpeed = -7.0f;

            Vector3 gravityMove = new Vector3(0f, m_gravitySpeed, 0f);
            Vector3 finalMove = (move * characterData.RuntimeStats.MovementSpeed) + m_externalForces + gravityMove;

            m_characterController.Move(finalMove * Time.deltaTime);

            m_externalForces = Vector3.Lerp(
                m_externalForces,
                Vector3.zero,
                5f * Time.deltaTime
            );

            animator.SetFloat("Move", Vector3.ClampMagnitude(move, 1f).magnitude);
            animator.SetBool("Grounded", m_characterController.isGrounded);
        }


        public void AddForce(Vector3 direction, float force)
        {
            m_externalForces += direction.normalized * force;
        }
    }
}
