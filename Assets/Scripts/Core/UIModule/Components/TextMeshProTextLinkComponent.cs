using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UApp.Core.UI.Components
{
    /// <summary>
    /// Компонент який опрацьовує клік по посиланням в тексті
    /// http://digitalnativestudios.com/textmeshpro/docs/rich-text/#link
    /// Посилання має бути в такому форматі <link="www">text</link> www - посилання яке відкриється. text - те що буде видно в тексті і на що потрібно клікнути
    /// </summary>
    [RequireComponent(typeof(TextMeshProUGUI))]
    [DisallowMultipleComponent]
    public class TextMeshProTextLinkComponent : MonoBehaviour, IPointerClickHandler
    {
        private TextMeshProUGUI _tmp;

        private TextMeshProUGUI TextMesh
        {
            get
            {
                if (_tmp == null)
                    _tmp = GetComponent<TextMeshProUGUI>();
                return _tmp;
            }
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            var linkIndex =
                TMP_TextUtilities.FindIntersectingLink(TextMesh, eventData.position, eventData.pressEventCamera);
            if (linkIndex == -1)
                return;
            var linkInfo = TextMesh.textInfo.linkInfo[linkIndex];
            var selectedLink = linkInfo.GetLinkID();
            if (selectedLink != "")
            {
                Application.OpenURL(selectedLink);
            }
        }
    }
}