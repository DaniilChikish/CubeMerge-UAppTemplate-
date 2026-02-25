using System;
using System.Linq;
using TMPro;
using UnityEngine;

namespace UApp.Core.InputOutput
{
    [CreateAssetMenu(fileName = "InputCharValidator", menuName = "Create InputCharValidator", order = 0)]
    [Serializable]
    public class InputCharValidator : TMP_InputValidator
    {
        [SerializeField] private string _forbiddenChars;

        public override char Validate(ref string text, ref int pos, char ch)
        {
            if (_forbiddenChars.Any(x => x == ch))
                return ch;
            
            text += ch;
            pos = text.Length;
            return ch;
        }
    }
}