using TMPro;
using UnityEngine;

namespace UApp.Core.UI.Windows.Components
{
    /// <summary>
    /// Счетчик чего-либо для UI элемента
    /// </summary>
    public class CounterDisplayComponent : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _textField;

        [SerializeField] private bool isHideIfZero = false;
        [SerializeField] private GameObject hideGameObject;

        public void SetValue(int value)
        {
            _textField.text = value.ToString();
            if (isHideIfZero)
                hideGameObject.SetActive(value != default);
        }
    }
}