using DG.Tweening;

namespace UnityEngine.UI.Extensions
{
    public class SwitchToggle : MonoBehaviour
    {
        [SerializeField] private RectTransform uiHandleRectTransform;

        [Space]
        [SerializeField] private Image bgImage;
        [SerializeField] private Sprite bgActive;
        [SerializeField] private Sprite bgInactive;

        [Space]
        [SerializeField] private Image handleImage;
        [SerializeField] private Sprite handleActive;
        [SerializeField] private Sprite handleInactive;

        [Space]
        [SerializeField] private Toggle toggle;

        private Vector2 handlePosition;

        private void Awake()
        {
            handlePosition = uiHandleRectTransform.anchoredPosition;

            toggle.onValueChanged.AddListener(OnSwitch);

            if (toggle.isOn)
                OnSwitch(true);
        }

        private void OnSwitch(bool on)
        {
            //uiHandleRectTransform.anchoredPosition = on ? handlePosition * -1 : handlePosition ; // no anim
            uiHandleRectTransform.DOAnchorPos(on ? handlePosition * -1 : handlePosition, 0.4f).SetEase(Ease.InOutBack);

            bgImage.sprite = on ? bgActive : bgInactive;

            handleImage.sprite = on ? handleActive : handleInactive;
        }

        public void ShowError()
        {
            if (toggle.isOn) return;

            var originalPosition = uiHandleRectTransform.anchoredPosition;

            uiHandleRectTransform.DOAnchorPos(handlePosition * 0f, 0.2f)
            .SetEase(Ease.Linear)
            .OnComplete(() =>
            {
                uiHandleRectTransform.DOAnchorPos(originalPosition, 0.2f).SetEase(Ease.Linear);
            });

            //handleImage.DOColor(Color.red, 0.2f)
            //.SetEase(Ease.Linear)
            //.OnComplete(() =>
            //{
            //    // Обратное изменение цвета на white за 0.2 секунды
            //    handleImage.DOColor(Color.white, 0.2f)
            //        .SetEase(Ease.Linear);
            //});
        }

        private void OnDestroy()
        {
            toggle.onValueChanged.RemoveListener(OnSwitch);
        }
    }
}