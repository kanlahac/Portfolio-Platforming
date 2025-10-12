using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Ui
{
    public class End : MonoBehaviour
    {
        [SerializeField] private RectTransform _container;
        [SerializeField] private Button _focusButton;
        private bool _isActive;


        private void Awake()
        {
            _container.localScale = Vector3.zero;
        }


        public void ShowEnd()
        {
            _container.DOKill();

            if (_isActive == true)
            {
                HideEnd();

                return;
            }

            DOVirtual.DelayedCall(2f, () => {
                _isActive = true;

                Time.timeScale = 0.0f;

                _container.DOScale(Vector3.one, 0.2f)
                    .SetEase(Ease.OutSine)
                    .SetUpdate(UpdateType.Normal, isIndependentUpdate: true);
            });
        }


        public void HideEnd()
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


        public void QuitGame()
        {
            Application.Quit();

            #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
            #endif
        }
    }
}