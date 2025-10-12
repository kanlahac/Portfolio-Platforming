using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Ui
{
    sealed class Pause : MonoBehaviour
    {
        [SerializeField] private InputActionReference _pauseAction;
        [SerializeField] private PlayerInput _playerInput;
        [SerializeField] private RectTransform _container;
        [SerializeField] private Button _focusButton;
        private bool _isActive;


        private void Awake()
        {
            _container.localScale = Vector3.zero;
        }


        private void OnEnable()
        {
            _pauseAction.action.performed += ShowPause;
            _playerInput.onControlsChanged += CheckCurrentGamepad;
        }


        private void OnDisable()
        {
            _pauseAction.action.performed -= ShowPause;
            _playerInput.onControlsChanged -= CheckCurrentGamepad;
        }


        private void ShowPause(InputAction.CallbackContext context)
        {
            _container.DOKill();

            if (_isActive == true)
            {
                HidePause();

                return;
            }

            _isActive = true;

            Time.timeScale = 0.0f;

            _container.DOScale(Vector3.one, 0.2f)
                .SetEase(Ease.OutSine)
                .SetUpdate(UpdateType.Normal, isIndependentUpdate: true);
        }


        public void HidePause()
        {
            _container.DOScale(Vector3.zero, 0.2f)
                .SetEase(Ease.InSine)
                .SetUpdate(UpdateType.Normal, isIndependentUpdate: true)
                .OnComplete(() =>
                {
                    _isActive = false;
                    Time.timeScale = 1.0f;
                });
        }


        private void CheckCurrentGamepad(PlayerInput playerInput)
        {
            if (playerInput.currentControlScheme == "Gamepad")
            {
                _focusButton.Select();
            }
            else
            {
                if (EventSystem.current.currentSelectedGameObject == _focusButton.gameObject)
                {
                    EventSystem.current.SetSelectedGameObject(null);
                }
            }
        }


        public void Restartlevel()
        {
            DOTween.KillAll();

            Scene current = SceneManager.GetActiveScene();

            SceneManager.LoadScene(current.buildIndex);

            Time.timeScale = 1f;
        }


        public void QuitGame()
        {
            Application.Quit();

            #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
            #endif
        }
    }
}