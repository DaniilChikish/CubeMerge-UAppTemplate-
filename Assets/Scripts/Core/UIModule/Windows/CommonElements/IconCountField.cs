using DG.Tweening;
using NaughtyAttributes;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UApp.Core.UI.Windows.CommonElements
{
    public class IconCountField : MonoBehaviour
    {
        [SerializeField] private Image _icon;
        [SerializeField] private TextMeshProUGUI _count;
        [SerializeField] private Color _defaultColor;
        [SerializeField] private Color _tintColor;
        [SerializeField] private GameObject _zeroObj;
        [SerializeField] private LayoutElement _layoutElement;
        [SerializeField] private int _infinityBorder = 999;
        [SerializeField, ReadOnly] Vector2 _size;
        [ShowNativeProperty]
        public Vector2 PreferedSize => _layoutElement != null ? new Vector2(_layoutElement.preferredWidth, _layoutElement.preferredHeight) : Vector2.zero;
        private string _pref = "";
        private string _suf = "";
        public virtual void Setup(string prefix, string suffix)
        {
            _pref = prefix;
            _suf = suffix;
        }

        public virtual void SetCount(int count, bool tint = false)
        {
            if (_zeroObj != null && count == 0)
            {
                _zeroObj.gameObject.SetActive(true);
                _icon.gameObject.SetActive(false);
                _count.gameObject.SetActive(false);
            }
            else if (count >= _infinityBorder)
            {
                if (_zeroObj != null)
                    _zeroObj.gameObject.SetActive(false);

                _count.gameObject.SetActive(true);

                _count.text = _pref + "∞" + _suf;

                if (tint)
                    _count.color = _tintColor;
                else
                    _count.color = _defaultColor;
            }
            else
            {
                if (_zeroObj != null)
                    _zeroObj.gameObject.SetActive(false);

                _count.gameObject.SetActive(true);

                _count.text = _pref + count.ToString() + _suf;

                if (tint)
                    _count.color = _tintColor;
                else
                    _count.color = _defaultColor;
            }

            LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)this.transform);
        }
        public void ForceSetText(string text)
        {
            _count.text = text;
        }
        public virtual void SetSprite(Sprite icon)
        {
            if (icon != null)
            {
                _icon.gameObject.SetActive(true);
                _icon.sprite = icon;
            }
            else
            {
                _icon.gameObject.SetActive(false);
            }
        }

        public virtual Tween DoScaleInTween(float duration)
        {
            var sequence = DOTween.Sequence();
            sequence.Append(_layoutElement.transform.DOScale(Vector3.one, duration).SetEase(Ease.OutSine));
            if (_layoutElement != null)
            {
                sequence.Join(_layoutElement.DOPreferredSize(_size, duration).SetEase(Ease.OutSine));
            }

            return sequence;
        }
        public virtual Tween DoScaleOutTween(float duration)
        {
            var sequence = DOTween.Sequence();
            sequence.Append(_layoutElement.transform.DOScale(Vector3.zero, duration).SetEase(Ease.InSine));
            if (_layoutElement != null)
            {
                sequence.Join(_layoutElement.DOPreferredSize(Vector2.zero, duration).SetEase(Ease.InSine));
            }

            return sequence;
        }

        private void OnValidate()
        {
            if (_layoutElement != null) _size = PreferedSize;
        }
    }
}
