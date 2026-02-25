using System.Linq;
using TMPro;
using UnityEngine;

namespace UApp.Core.InputOutput
{
    /// <summary>
    /// Компонент нужен для валидации вводимых символов в TMP_InputField и ограничения вводимых символов
    /// Есть юнитевский TMP_InputValidator, но при его использовании перестает работать ограничение вводимых символов,
    /// баг юнити: "https://issuetracker.unity3d.com/issues/character-limit-of-input-field-is-bypassed-when-using-a-custom-tmp-inputvalidator"/
    /// </summary>
    [RequireComponent(typeof(TMP_InputField))]
    public class TMPInputCharValidator : MonoBehaviour
    {
        [SerializeField] private TMP_InputField _input;
        [SerializeField] private string _forbiddenChars;
        
        private int _characterLimit;

        private void Start()
        {
            _input.onValidateInput += OnValidateInput;
            _characterLimit = _input.characterLimit;
        }
        
        private void OnDestroy()
        {
            _input.onValidateInput -= OnValidateInput;
        }

        private char OnValidateInput(string text, int charindex, char addedchar)
        {
            if (_forbiddenChars.Any(x => x == addedchar))
                return new char();

            return text.Length > _characterLimit ? text[text.Length - 1] : addedchar;
        }
    }
}