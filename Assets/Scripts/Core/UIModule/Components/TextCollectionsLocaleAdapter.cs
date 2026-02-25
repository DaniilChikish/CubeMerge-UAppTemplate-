using UApp.Core.Main.Interfaces;
using System.Linq;
using TMPro;
using UnityEngine;

namespace UApp.Core.UI.Components
{
    [System.Serializable]
    public class TextCollectionsLocaleAdapter : IUpdateable
    {
        [SerializeField] private TMP_Text[] textsSources = new TMP_Text[2];

        [SerializeField] private TMP_Text resultText;

        [SerializeField] private string formatString = "{0}: {1}";

        public void CallUpdate()
        {
            string[] argStrings = textsSources.Select(x => x.text).ToArray(); //optional TODO remove linq
            resultText.text = string.Format(formatString, argStrings);
        }
    }
}