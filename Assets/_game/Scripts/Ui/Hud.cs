using TMPro;
using UnityEngine;

namespace Ui
{
    sealed class Hud : MonoBehaviour
    {
        [SerializeField] private LevelData _levelData;
        [SerializeField] private TextMeshProUGUI _deathsText;
        [SerializeField] private TextMeshProUGUI _collectablesText;
        [SerializeField] private TextMeshProUGUI _mugsText;


        private void OnEnable()
        {
            _levelData.OnValueChange += UpdateHud;
        }
        

        private void OnDisable()
        {
            _levelData.OnValueChange -= UpdateHud;
        }


        private void Awake()
        {
            _deathsText.text = "0";
            _collectablesText.text = "0 / 7";
            _mugsText.text = "0 / 90";
        }


        private void UpdateHud()
        {
            _deathsText.text = _levelData.Deaths.ToString();
            _collectablesText.text = _levelData.Collectables.ToString() + " / 7";
            _mugsText.text = _levelData.Mugs.ToString() + " / 90";
        }
    }
}
