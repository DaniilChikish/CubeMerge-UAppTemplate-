using UApp.Core.UI.Components;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace UApp.Core.UI.Windows.CommonElements
{
    public class ButtonWithImageText : MonoBehaviour
    {
        [SerializeField] private Button _button;
        [SerializeField] private Image _icon;
        [SerializeField] private BindLocale _lable;

        public void SetTextKey(string key)
        {
            if (_lable != null)
                _lable.Localize(key);
        }
        public void SetText(string text)
        {
            if (_lable != null)
                _lable.TextMesh.text = text;
        }
        public void SetIcon(Sprite icon)
        {
            if (_icon != null)
                _icon.sprite = icon;
        }
        public void SetAction(UnityAction onClick)
        {
            if (_button != null)
            {
                _button.onClick.RemoveAllListeners();
                _button.onClick.AddListener(onClick);
            }
        }

        public Button GetButton()
        {
            return _button;
        }

#if UNITY_EDITOR
        [ContextMenu("Bind Fields")]
        public void BindFields()
        {
            _button = this.gameObject.GetComponent<Button>();
            _icon = this.gameObject.GetComponentInChildren<Image>();
            _lable = this.gameObject.GetComponentInChildren<BindLocale>();
        }
#endif
    }
}
